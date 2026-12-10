#if NET20
// .NET Framework 2.0 에 없는 형식 가운데 컴파일러 / 이 라이브러리가 필요로 하는 것만 채운다.
namespace System.Runtime.CompilerServices
{
    /// <summary>확장 메서드 (this 인자) 를 쓰려면 컴파일러가 찾는 특성.</summary>
    [AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class ExtensionAttribute : Attribute { }
}

namespace System.IO
{
    /// <summary>.NET Framework 4 에서 생긴 Stream 메서드.</summary>
    public static class Net20StreamExtensions
    {
        public static void CopyTo(this Stream Source, Stream Destination) { CopyTo(Source, Destination, 81920); }
        public static void CopyTo(this Stream Source, Stream Destination, int BufferSize)
        {
            if (Destination == null) throw new ArgumentNullException("Destination");
            byte[] buffer = new byte[BufferSize];
            int n;
            while ((n = Source.Read(buffer, 0, buffer.Length)) > 0) Destination.Write(buffer, 0, n);
        }
    }
}
#endif
