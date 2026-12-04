using System;

namespace DatastoresDX.Runtime
{
    /// <summary>
    /// Put on a DataReference field to show the element with its parents in the Datastores tree, like "Starter Level / Exit".
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class ShowDataPathAttribute : Attribute { }
}
