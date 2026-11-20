using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace CommandLine
{
    [AttributeUsage(AttributeTargets.Property)]
    public class OptionAttribute : Attribute
    {
        public string LongName { get; set; }
        public char ShortName { get; set; }
        public bool Required { get; set; }
        public object Default { get; set; }
        public string HelpText { get; set; }
        public string SetName { get; set; }
        public char Separator { get; set; }

        public OptionAttribute() { }
        public OptionAttribute(string longName) { LongName = longName; }
        public OptionAttribute(char shortName, string longName) { ShortName = shortName; LongName = longName; }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class ValueAttribute : Attribute
    {
        public int Index { get; private set; }
        public bool Required { get; set; }
        public string HelpText { get; set; }

        public ValueAttribute(int index) { Index = index; }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class VerbAttribute : Attribute
    {
        public string Name { get; private set; }
        public string HelpText { get; set; }

        public VerbAttribute(string name) { Name = name; }
    }

    public abstract class Error
    {
        public ErrorType Tag { get; protected set; }
    }

    public enum ErrorType
    {
        BadFormatTokenError, MissingValueOptionError, UnknownOptionError,
        MissingRequiredOptionError, MutuallyExclusiveSetError,
        BadFormatConversionError, SequenceOutOfRangeError,
        RepeatedOptionError, NoVerbSelectedError, BadVerbSelectedError,
        HelpRequestedError, HelpVerbRequestedError, VersionRequestedError
    }

    public class HelpRequestedError : Error { public HelpRequestedError() { Tag = ErrorType.HelpRequestedError; } }
    public class VersionRequestedError : Error { public VersionRequestedError() { Tag = ErrorType.VersionRequestedError; } }
    public class NoVerbSelectedError : Error { public NoVerbSelectedError() { Tag = ErrorType.NoVerbSelectedError; } }
    public class BadVerbSelectedError : Error
    {
        public string Token { get; private set; }
        public BadVerbSelectedError(string token) { Tag = ErrorType.BadVerbSelectedError; Token = token; }
    }

    public static class ErrorExtensions
    {
        public static bool IsHelp(this IEnumerable<Error> errors)
        {
            return errors.Any(e => e.Tag == ErrorType.HelpRequestedError || e.Tag == ErrorType.HelpVerbRequestedError);
        }
        public static bool IsVersion(this IEnumerable<Error> errors)
        {
            return errors.Any(e => e.Tag == ErrorType.VersionRequestedError);
        }
    }

    public class ParserResult<T>
    {
        internal object Value { get; set; }
        internal List<Error> Errors { get; set; }
        internal Type MatchedType { get; set; }

        internal ParserResult() { Errors = new List<Error>(); }

        public ParserResult<T> WithParsed<TSub>(Action<TSub> action)
        {
            if (Value != null && Value is TSub)
                action((TSub)Value);
            return this;
        }

        public ParserResult<T> WithParsed(Action<T> action)
        {
            if (Value != null && Value is T)
                action((T)Value);
            return this;
        }

        public ParserResult<T> WithNotParsed(Action<IEnumerable<Error>> action)
        {
            if (Value == null && Errors.Count > 0)
                action(Errors);
            return this;
        }
    }

    public class Parser : IDisposable
    {
        private bool _caseSensitive = true;
        public bool CaseInsensitiveEnumValues { get; set; }
        public bool CaseSensitive
        {
            get { return _caseSensitive; }
            set { _caseSensitive = value; }
        }
        public System.IO.TextWriter HelpWriter { get; set; }

        private static readonly Parser _default = new Parser();
        public static Parser Default { get { return _default; } }

        public Parser() { }
        public Parser(Action<Parser> configure) { configure(this); }

        public ParserResult<object> ParseArguments<T>(string[] args)
        {
            return ParseSingle(typeof(T), args);
        }

        public ParserResult<object> ParseArguments<T1, T2>(string[] args)
        {
            return ParseVerbs(new[] { typeof(T1), typeof(T2) }, args);
        }

        public ParserResult<object> ParseArguments<T1, T2, T3>(string[] args)
        {
            return ParseVerbs(new[] { typeof(T1), typeof(T2), typeof(T3) }, args);
        }

        public ParserResult<object> ParseArguments<T1, T2, T3, T4>(string[] args)
        {
            return ParseVerbs(new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4) }, args);
        }

        public ParserResult<object> ParseArguments<T1, T2, T3, T4, T5>(string[] args)
        {
            return ParseVerbs(new[] { typeof(T1), typeof(T2), typeof(T3), typeof(T4), typeof(T5) }, args);
        }

        private ParserResult<object> ParseVerbs(Type[] types, string[] args)
        {
            var result = new ParserResult<object>();
            if (args.Length == 0)
            {
                result.Errors.Add(new NoVerbSelectedError());
                return result;
            }

            string verbName = args[0];
            Type matched = null;
            foreach (var t in types)
            {
                var attr = (VerbAttribute)Attribute.GetCustomAttribute(t, typeof(VerbAttribute));
                if (attr != null && string.Equals(attr.Name, verbName, StringComparison.OrdinalIgnoreCase))
                {
                    matched = t;
                    break;
                }
            }

            if (matched == null)
            {
                if (verbName == "--help" || verbName == "-h")
                    result.Errors.Add(new HelpRequestedError());
                else if (verbName == "--version")
                    result.Errors.Add(new VersionRequestedError());
                else
                    result.Errors.Add(new BadVerbSelectedError(verbName));
                return result;
            }

            string[] remaining = new string[args.Length - 1];
            Array.Copy(args, 1, remaining, 0, remaining.Length);
            return ParseSingle(matched, remaining);
        }

        private ParserResult<object> ParseSingle(Type type, string[] args)
        {
            var result = new ParserResult<object>();
            var instance = Activator.CreateInstance(type);
            var comparison = _caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

            var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var optionMap = new Dictionary<string, Tuple<PropertyInfo, OptionAttribute>>();

            foreach (var prop in props)
            {
                var optAttr = (OptionAttribute)Attribute.GetCustomAttribute(prop, typeof(OptionAttribute));
                if (optAttr == null) continue;
                if (!string.IsNullOrEmpty(optAttr.LongName))
                    optionMap["--" + optAttr.LongName] = Tuple.Create(prop, optAttr);
                if (optAttr.ShortName != '\0')
                    optionMap["-" + optAttr.ShortName] = Tuple.Create(prop, optAttr);

                if (optAttr.Default != null)
                    SetPropertyValue(prop, instance, optAttr.Default.ToString(), optAttr);
            }

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                if (arg == "--help" || arg == "-h")
                {
                    result.Errors.Add(new HelpRequestedError());
                    return result;
                }
                if (arg == "--version")
                {
                    result.Errors.Add(new VersionRequestedError());
                    return result;
                }

                Tuple<PropertyInfo, OptionAttribute> match = null;
                foreach (var kv in optionMap)
                {
                    if (string.Equals(kv.Key, arg, comparison))
                    {
                        match = kv.Value;
                        break;
                    }
                }

                if (match != null)
                {
                    var prop = match.Item1;
                    var attr = match.Item2;
                    if (prop.PropertyType == typeof(bool))
                    {
                        prop.SetValue(instance, true, null);
                    }
                    else if (i + 1 < args.Length)
                    {
                        i++;
                        SetPropertyValue(prop, instance, args[i], attr);
                    }
                }
            }

            result.Value = instance;
            result.MatchedType = type;
            return result;
        }

        private static void SetPropertyValue(PropertyInfo prop, object instance, string value, OptionAttribute attr)
        {
            var propType = prop.PropertyType;

            if (propType == typeof(string))
            {
                prop.SetValue(instance, value, null);
            }
            else if (propType == typeof(bool))
            {
                bool b;
                if (bool.TryParse(value, out b))
                    prop.SetValue(instance, b, null);
            }
            else if (propType == typeof(int))
            {
                int n;
                if (int.TryParse(value, out n))
                    prop.SetValue(instance, n, null);
            }
            else if (propType == typeof(long) || propType == typeof(Int64))
            {
                long l;
                if (long.TryParse(value, out l))
                    prop.SetValue(instance, l, null);
            }
            else if (propType == typeof(IEnumerable<string>) || propType == typeof(IList<string>) || propType == typeof(List<string>))
            {
                char sep = attr != null && attr.Separator != '\0' ? attr.Separator : ',';
                var parts = value.Split(new[] { sep }, StringSplitOptions.None);
                prop.SetValue(instance, parts.ToList(), null);
            }
            else if (propType == typeof(string[]))
            {
                char sep = attr != null && attr.Separator != '\0' ? attr.Separator : ',';
                prop.SetValue(instance, value.Split(new[] { sep }, StringSplitOptions.None), null);
            }
        }

        public void Dispose() { }
    }
}
