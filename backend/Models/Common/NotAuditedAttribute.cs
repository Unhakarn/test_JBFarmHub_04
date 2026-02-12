using System;

namespace Jbfarmhubbend.Models.Common
{
    /// <summary>
    /// Properties marked with this attribute will be excluded from Audit Logging.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class NotAuditedAttribute : Attribute
    {
    }
}
