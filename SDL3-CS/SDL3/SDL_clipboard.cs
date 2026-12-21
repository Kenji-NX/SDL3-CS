// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SDL
{
    using unsafe SDL_ClipboardDataCallback = delegate* unmanaged[Cdecl]<nint, byte*, nuint*, nint>;
    using unsafe SDL_ClipboardCleanupCallback = delegate* unmanaged[Cdecl]<nint, void>;

    public partial class SDL3
    {
        [LibraryImport("SDL3", StringMarshalling = StringMarshalling.Utf8)]
        [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
        private static unsafe partial SDLBool SDL_SetClipboardData(SDL_ClipboardDataCallback callback, SDL_ClipboardCleanupCallback cleanup, nint userdata, string[] mime_types, nuint num_mime_types);

        public static unsafe SDLBool SDL_SetClipboardData(SDL_ClipboardDataCallback callback, SDL_ClipboardCleanupCallback cleanup, nint userdata, params string[] mime_types)
            => SDL_SetClipboardData(callback, cleanup, userdata, mime_types, (nuint)mime_types.Length);
    }
}
