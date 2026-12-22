using System;
using UnityEngine;

namespace ClickToEarn.Attributes
{
    /// <summary>
    /// Shows a serialized field in the inspector but does not allow editing it.
    /// For auto-properties use the field target: <c>[field: SerializeField] [field: ReadOnly]</c>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ReadOnlyAttribute : PropertyAttribute
    { }
}
