using SimHub.Plugins;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace OBSStudioControl.Diagnostics
{
    public static class ApiScanner
    {
        // =========================================================
        // FULL REPORT
        // =========================================================

        public static string GenerateFullReport()
        {
            StringBuilder report =
                new StringBuilder();

            report.AppendLine(
                "OBS Studio Control - API Documentation Dump"
            );

            report.AppendLine(
                "Generated: " + DateTime.Now
            );

            report.AppendLine(
                new string('=', 80)
            );

            report.AppendLine();


            // =====================================================
            // SIMHUB SDK
            // =====================================================

            report.AppendLine(
                "SIMHUB SDK"
            );

            report.AppendLine(
                new string('=', 80)
            );

            report.AppendLine();

            Assembly simHubAssembly =
                typeof(PluginManager).Assembly;

            ScanAssembly(
                report,
                simHubAssembly
            );


            // =====================================================
            // OBS STUDIO CONTROL
            // =====================================================

            report.AppendLine();
            report.AppendLine();

            report.AppendLine(
                "OBS STUDIO CONTROL"
            );

            report.AppendLine(
                new string('=', 80)
            );

            report.AppendLine();

            Assembly pluginAssembly =
                Assembly.GetExecutingAssembly();

            ScanAssembly(
                report,
                pluginAssembly
            );


            string filePath =
                GetDesktopFilePath(
                    "OBSStudioControl_API_Dump.txt"
                );

            SaveReport(
                filePath,
                report
            );

            return filePath;
        }


        // =========================================================
        // SIMHUB INPUT / CONTROL REPORT
        // =========================================================

        public static string GenerateSimHubInputReport()
        {
            StringBuilder report =
                new StringBuilder();

            report.AppendLine(
                "OBS Studio Control - SimHub Input / Control API Dump"
            );

            report.AppendLine(
                "Generated: " + DateTime.Now
            );

            report.AppendLine();

            report.AppendLine(
                "Purpose:"
            );

            report.AppendLine(
                "Discover APIs related to Input, Control, Mapping, Action,"
            );

            report.AppendLine(
                "Binding, Picker, PressType and Dialog infrastructure."
            );

            report.AppendLine();

            report.AppendLine(
                new string('=', 100)
            );

            report.AppendLine();


            Assembly simHubAssembly =
                typeof(PluginManager).Assembly;

            report.AppendLine(
                "Assembly: " + simHubAssembly.FullName
            );

            report.AppendLine();

            report.AppendLine(
                "FILTER KEYWORDS"
            );

            report.AppendLine(
                string.Join(
                    ", ",
                    InputKeywords
                )
            );

            report.AppendLine();

            report.AppendLine(
                new string('=', 100)
            );


            Type[] types =
                GetAssemblyTypes(
                    simHubAssembly
                );


            // =====================================================
            // TYPES MATCHING BY NAME
            // =====================================================

            report.AppendLine();
            report.AppendLine();
            report.AppendLine(
                "TYPES MATCHING FILTER BY NAME"
            );

            report.AppendLine(
                new string('=', 100)
            );


            Type[] matchingTypes =
                types
                    .Where(TypeMatchesInputFilter)
                    .OrderBy(t => t.FullName)
                    .ToArray();


            foreach (Type type in matchingTypes)
            {
                ScanTypeDetailed(
                    report,
                    type
                );
            }


            // =====================================================
            // TYPES WITH MATCHING MEMBERS
            // =====================================================

            report.AppendLine();
            report.AppendLine();
            report.AppendLine(
                "OTHER TYPES CONTAINING MATCHING MEMBERS"
            );

            report.AppendLine(
                new string('=', 100)
            );


            Type[] memberMatchingTypes =
                types
                    .Where(
                        t =>
                            !TypeMatchesInputFilter(t) &&
                            TypeContainsMatchingMember(t)
                    )
                    .OrderBy(t => t.FullName)
                    .ToArray();


            foreach (Type type in memberMatchingTypes)
            {
                ScanMatchingMembersOnly(
                    report,
                    type
                );
            }


            // =====================================================
            // PLUGIN MANAGER - ALWAYS INCLUDE
            // =====================================================

            report.AppendLine();
            report.AppendLine();
            report.AppendLine(
                "PLUGINMANAGER - COMPLETE PUBLIC API"
            );

            report.AppendLine(
                new string('=', 100)
            );

            ScanTypeDetailed(
                report,
                typeof(PluginManager)
            );


            // =====================================================
            // SUMMARY
            // =====================================================

            report.AppendLine();
            report.AppendLine();
            report.AppendLine(
                "SUMMARY"
            );

            report.AppendLine(
                new string('=', 100)
            );

            report.AppendLine(
                "Types matching by name: "
                + matchingTypes.Length
            );

            report.AppendLine(
                "Additional types with matching members: "
                + memberMatchingTypes.Length
            );


            string filePath =
                GetDesktopFilePath(
                    "OBSStudioControl_SimHub_Input_API_Dump.txt"
                );

            SaveReport(
                filePath,
                report
            );

            return filePath;
        }


        // =========================================================
        // FILTER
        // =========================================================

        private static readonly string[] InputKeywords =
        {
            "Input",
            "Control",
            "Mapping",
            "Action",
            "Binding",
            "Bind",
            "Picker",
            "Pick",
            "PressType",
            "Pressed",
            "Released",
            "Triggered",
            "Shortcut",
            "Hotkey",
            "Keybind",
            "Button",
            "Controller",
            "Dialog"
        };


        private static bool TypeMatchesInputFilter(
            Type type)
        {
            if (type == null)
            {
                return false;
            }

            string typeName =
                type.FullName ?? type.Name;

            return ContainsKeyword(
                typeName
            );
        }


        private static bool TypeContainsMatchingMember(
            Type type)
        {
            try
            {
                BindingFlags flags =
                    BindingFlags.Public |
                    BindingFlags.Instance |
                    BindingFlags.Static |
                    BindingFlags.DeclaredOnly;


                if (type
                    .GetMethods(flags)
                    .Any(
                        m =>
                            ContainsKeyword(m.Name)
                    ))
                {
                    return true;
                }


                if (type
                    .GetProperties(flags)
                    .Any(
                        p =>
                            ContainsKeyword(p.Name) ||
                            ContainsKeyword(
                                p.PropertyType?.FullName
                            )
                    ))
                {
                    return true;
                }


                if (type
                    .GetEvents(flags)
                    .Any(
                        e =>
                            ContainsKeyword(e.Name) ||
                            ContainsKeyword(
                                e.EventHandlerType?.FullName
                            )
                    ))
                {
                    return true;
                }


                if (type
                    .GetFields(flags)
                    .Any(
                        f =>
                            ContainsKeyword(f.Name) ||
                            ContainsKeyword(
                                f.FieldType?.FullName
                            )
                    ))
                {
                    return true;
                }
            }
            catch
            {
                // Ignore reflection errors from unrelated types.
            }

            return false;
        }


        private static bool MemberMatchesInputFilter(
            MemberInfo member)
        {
            if (member == null)
            {
                return false;
            }

            if (ContainsKeyword(member.Name))
            {
                return true;
            }


            if (member is MethodInfo method)
            {
                if (ContainsKeyword(
                    method.ReturnType?.FullName))
                {
                    return true;
                }

                foreach (
                    ParameterInfo parameter
                    in method.GetParameters())
                {
                    if (ContainsKeyword(
                        parameter.ParameterType?.FullName))
                    {
                        return true;
                    }

                    if (ContainsKeyword(
                        parameter.Name))
                    {
                        return true;
                    }
                }
            }


            if (member is PropertyInfo property)
            {
                if (ContainsKeyword(
                    property.PropertyType?.FullName))
                {
                    return true;
                }
            }


            if (member is EventInfo eventInfo)
            {
                if (ContainsKeyword(
                    eventInfo.EventHandlerType?.FullName))
                {
                    return true;
                }
            }


            if (member is FieldInfo field)
            {
                if (ContainsKeyword(
                    field.FieldType?.FullName))
                {
                    return true;
                }
            }


            return false;
        }


        private static bool ContainsKeyword(
            string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            foreach (string keyword in InputKeywords)
            {
                if (text.IndexOf(
                    keyword,
                    StringComparison.OrdinalIgnoreCase
                ) >= 0)
                {
                    return true;
                }
            }

            return false;
        }


        // =========================================================
        // ASSEMBLY SCAN
        // =========================================================

        private static void ScanAssembly(
            StringBuilder report,
            Assembly assembly)
        {
            report.AppendLine(
                "Assembly: " + assembly.FullName
            );

            report.AppendLine();

            Type[] types =
                GetAssemblyTypes(
                    assembly
                );

            foreach (Type type in types)
            {
                ScanTypeDetailed(
                    report,
                    type
                );
            }
        }


        private static Type[] GetAssemblyTypes(
            Assembly assembly)
        {
            try
            {
                return assembly
                    .GetTypes()
                    .Where(t => t != null)
                    .OrderBy(t => t.FullName)
                    .ToArray();
            }
            catch (
                ReflectionTypeLoadException ex)
            {
                return ex.Types
                    .Where(t => t != null)
                    .OrderBy(t => t.FullName)
                    .ToArray();
            }
        }


        // =========================================================
        // FULL TYPE
        // =========================================================

        private static void ScanTypeDetailed(
            StringBuilder report,
            Type type)
        {
            if (type == null)
            {
                return;
            }

            report.AppendLine();
            report.AppendLine(
                new string('-', 100)
            );

            report.AppendLine(
                "TYPE: " + type.FullName
            );

            report.AppendLine(
                "Kind: " + GetTypeKind(type)
            );

            report.AppendLine(
                new string('-', 100)
            );


            if (type.BaseType != null)
            {
                report.AppendLine(
                    "Base Type: "
                    + FormatType(type.BaseType)
                );
            }


            Type[] interfaces;

            try
            {
                interfaces =
                    type.GetInterfaces();
            }
            catch
            {
                interfaces =
                    new Type[0];
            }


            if (interfaces.Length > 0)
            {
                report.AppendLine();
                report.AppendLine(
                    "INTERFACES"
                );

                foreach (Type interfaceType in interfaces)
                {
                    report.AppendLine(
                        "  "
                        + FormatType(interfaceType)
                    );
                }
            }


            ScanConstructors(
                report,
                type,
                false
            );

            ScanFields(
                report,
                type,
                false
            );

            ScanProperties(
                report,
                type,
                false
            );

            ScanEvents(
                report,
                type,
                false
            );

            ScanMethods(
                report,
                type,
                false
            );
        }


        // =========================================================
        // MATCHING MEMBERS ONLY
        // =========================================================

        private static void ScanMatchingMembersOnly(
            StringBuilder report,
            Type type)
        {
            report.AppendLine();
            report.AppendLine(
                new string('-', 100)
            );

            report.AppendLine(
                "TYPE: " + type.FullName
            );

            report.AppendLine(
                new string('-', 100)
            );

            ScanConstructors(
                report,
                type,
                true
            );

            ScanFields(
                report,
                type,
                true
            );

            ScanProperties(
                report,
                type,
                true
            );

            ScanEvents(
                report,
                type,
                true
            );

            ScanMethods(
                report,
                type,
                true
            );
        }


        // =========================================================
        // CONSTRUCTORS
        // =========================================================

        private static void ScanConstructors(
            StringBuilder report,
            Type type,
            bool filter)
        {
            ConstructorInfo[] constructors;

            try
            {
                constructors =
                    type.GetConstructors(
                        BindingFlags.Public |
                        BindingFlags.Instance |
                        BindingFlags.Static
                    );
            }
            catch
            {
                return;
            }


            if (filter)
            {
                constructors =
                    constructors
                        .Where(
                            c =>
                                c.GetParameters()
                                    .Any(
                                        p =>
                                            ContainsKeyword(
                                                p.ParameterType?.FullName
                                            ) ||
                                            ContainsKeyword(
                                                p.Name
                                            )
                                    )
                        )
                        .ToArray();
            }


            if (constructors.Length == 0)
            {
                return;
            }


            report.AppendLine();
            report.AppendLine(
                "CONSTRUCTORS"
            );


            foreach (
                ConstructorInfo constructor
                in constructors)
            {
                report.AppendLine(
                    "  "
                    + FormatConstructor(
                        constructor
                    )
                );
            }
        }


        // =========================================================
        // FIELDS
        // =========================================================

        private static void ScanFields(
            StringBuilder report,
            Type type,
            bool filter)
        {
            FieldInfo[] fields;

            try
            {
                fields =
                    type.GetFields(
                        BindingFlags.Public |
                        BindingFlags.Instance |
                        BindingFlags.Static |
                        BindingFlags.DeclaredOnly
                    );
            }
            catch
            {
                return;
            }


            if (filter)
            {
                fields =
                    fields
                        .Where(
                            MemberMatchesInputFilter
                        )
                        .ToArray();
            }


            if (fields.Length == 0)
            {
                return;
            }


            report.AppendLine();
            report.AppendLine(
                "FIELDS"
            );


            foreach (
                FieldInfo field
                in fields)
            {
                report.AppendLine(
                    "  "
                    + FormatType(
                        field.FieldType
                    )
                    + " "
                    + field.Name
                );
            }
        }


        // =========================================================
        // PROPERTIES
        // =========================================================

        private static void ScanProperties(
            StringBuilder report,
            Type type,
            bool filter)
        {
            PropertyInfo[] properties;

            try
            {
                properties =
                    type.GetProperties(
                        BindingFlags.Public |
                        BindingFlags.Instance |
                        BindingFlags.Static |
                        BindingFlags.DeclaredOnly
                    );
            }
            catch
            {
                return;
            }


            if (filter)
            {
                properties =
                    properties
                        .Where(
                            MemberMatchesInputFilter
                        )
                        .ToArray();
            }


            if (properties.Length == 0)
            {
                return;
            }


            report.AppendLine();
            report.AppendLine(
                "PROPERTIES"
            );


            foreach (
                PropertyInfo property
                in properties)
            {
                string access =
                    GetPropertyAccess(
                        property
                    );

                report.AppendLine(
                    "  "
                    + FormatType(
                        property.PropertyType
                    )
                    + " "
                    + property.Name
                    + " "
                    + access
                );
            }
        }


        // =========================================================
        // EVENTS
        // =========================================================

        private static void ScanEvents(
            StringBuilder report,
            Type type,
            bool filter)
        {
            EventInfo[] events;

            try
            {
                events =
                    type.GetEvents(
                        BindingFlags.Public |
                        BindingFlags.Instance |
                        BindingFlags.Static |
                        BindingFlags.DeclaredOnly
                    );
            }
            catch
            {
                return;
            }


            if (filter)
            {
                events =
                    events
                        .Where(
                            MemberMatchesInputFilter
                        )
                        .ToArray();
            }


            if (events.Length == 0)
            {
                return;
            }


            report.AppendLine();
            report.AppendLine(
                "EVENTS"
            );


            foreach (
                EventInfo eventInfo
                in events)
            {
                report.AppendLine(
                    "  "
                    + FormatType(
                        eventInfo.EventHandlerType
                    )
                    + " "
                    + eventInfo.Name
                );
            }
        }


        // =========================================================
        // METHODS
        // =========================================================

        private static void ScanMethods(
            StringBuilder report,
            Type type,
            bool filter)
        {
            MethodInfo[] methods;

            try
            {
                methods =
                    type.GetMethods(
                        BindingFlags.Public |
                        BindingFlags.Instance |
                        BindingFlags.Static |
                        BindingFlags.DeclaredOnly
                    )
                    .Where(
                        m => !m.IsSpecialName
                    )
                    .OrderBy(
                        m => m.Name
                    )
                    .ToArray();
            }
            catch
            {
                return;
            }


            if (filter)
            {
                methods =
                    methods
                        .Where(
                            MemberMatchesInputFilter
                        )
                        .ToArray();
            }


            if (methods.Length == 0)
            {
                return;
            }


            report.AppendLine();
            report.AppendLine(
                "METHODS"
            );


            foreach (
                MethodInfo method
                in methods)
            {
                report.AppendLine(
                    "  "
                    + FormatMethod(
                        method
                    )
                );
            }
        }


        // =========================================================
        // FORMAT
        // =========================================================

        private static string FormatMethod(
            MethodInfo method)
        {
            string parameters =
                string.Join(
                    ", ",
                    method.GetParameters()
                        .Select(
                            FormatParameter
                        )
                );

            return
                FormatType(
                    method.ReturnType
                )
                + " "
                + method.Name
                + "("
                + parameters
                + ")";
        }


        private static string FormatConstructor(
            ConstructorInfo constructor)
        {
            string parameters =
                string.Join(
                    ", ",
                    constructor.GetParameters()
                        .Select(
                            FormatParameter
                        )
                );

            return
                constructor.DeclaringType.Name
                + "("
                + parameters
                + ")";
        }


        private static string FormatParameter(
            ParameterInfo parameter)
        {
            string text =
                FormatType(
                    parameter.ParameterType
                )
                + " "
                + parameter.Name;


            if (parameter.IsOptional)
            {
                text +=
                    " = "
                    + FormatDefaultValue(
                        parameter.DefaultValue
                    );
            }

            return text;
        }


        private static string FormatDefaultValue(
            object value)
        {
            if (value == null)
            {
                return "null";
            }

            if (value == DBNull.Value)
            {
                return "null";
            }

            if (value is string)
            {
                return
                    "\""
                    + value
                    + "\"";
            }

            return value.ToString();
        }


        private static string FormatType(
            Type type)
        {
            if (type == null)
            {
                return "null";
            }


            if (type.IsByRef)
            {
                return
                    FormatType(
                        type.GetElementType()
                    )
                    + "&";
            }


            if (type.IsArray)
            {
                return
                    FormatType(
                        type.GetElementType()
                    )
                    + "[]";
            }


            if (type.IsGenericType)
            {
                string genericName =
                    type.Name.Split('`')[0];

                string arguments =
                    string.Join(
                        ", ",
                        type.GetGenericArguments()
                            .Select(
                                FormatType
                            )
                    );

                return
                    genericName
                    + "<"
                    + arguments
                    + ">";
            }


            return type.Name;
        }


        private static string GetPropertyAccess(
            PropertyInfo property)
        {
            List<string> access =
                new List<string>();

            if (property.CanRead)
            {
                access.Add("get");
            }

            if (property.CanWrite)
            {
                access.Add("set");
            }

            if (access.Count == 0)
            {
                return "";
            }

            return
                "{ "
                + string.Join(
                    "; ",
                    access
                )
                + "; }";
        }


        private static string GetTypeKind(
            Type type)
        {
            if (type.IsInterface)
            {
                return "Interface";
            }

            if (type.IsEnum)
            {
                return "Enum";
            }

            if (type.IsValueType)
            {
                return "Struct";
            }

            if (type.IsAbstract &&
                type.IsSealed)
            {
                return "Static Class";
            }

            return "Class";
        }


        // =========================================================
        // FILE
        // =========================================================

        private static string GetDesktopFilePath(
            string fileName)
        {
            string desktop =
                Environment.GetFolderPath(
                    Environment.SpecialFolder
                        .DesktopDirectory
                );

            return Path.Combine(
                desktop,
                fileName
            );
        }


        private static void SaveReport(
            string filePath,
            StringBuilder report)
        {
            File.WriteAllText(
                filePath,
                report.ToString(),
                Encoding.UTF8
            );
        }
    }
}