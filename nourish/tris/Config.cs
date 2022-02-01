using System;

namespace nourish.tris
{
    internal class Config
    {
        public static byte[] KeyBytes => Convert.FromBase64String(keyBase64);
        public static string keyBase64 => "44SXJhfyBX72dqIdv9HiPlfyfmzWKDy3I89X324mTkM=";
    }
}