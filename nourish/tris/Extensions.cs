using System;
using System.IO;
using System.Resources;

namespace nourish.tris
{
    public static class ResourceExtensions
    {
        public static MemoryStream GetMemoryStream(this ResourceManager resourceManager, string name)
        {
            var resource = resourceManager.GetObject(name);

            if (resource is byte[])
                return new MemoryStream((byte[]) resource);
            throw new InvalidCastException("The specified resource is not a binary resource.");
        }
    }
}