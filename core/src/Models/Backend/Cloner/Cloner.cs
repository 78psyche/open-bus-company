using System;
using System.Collections.Generic;
using System.Reflection;

using FastCloner.Code;

namespace OpenCompany.Models.Backend.Cloner;


public static class Cloner
{
    /// <summary>
    /// Returns a deep copy of the given object.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <returns></returns>
    public static T? DeepClone<T>(T source)
    {
        return FastCloner.FastCloner.DeepClone(source);
    }
}