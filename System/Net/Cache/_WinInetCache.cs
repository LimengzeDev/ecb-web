using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace System.Net.Cache
{
	// Token: 0x02000319 RID: 793
	internal static class _WinInetCache
	{
		// Token: 0x06001C36 RID: 7222 RVA: 0x00085D78 File Offset: 0x00083F78
		internal unsafe static _WinInetCache.Status LookupInfo(_WinInetCache.Entry entry)
		{
			byte[] array = new byte[2048];
			int num = array.Length;
			byte[] array2 = array;
			for (int i = 0; i < 64; i++)
			{
				try
				{
					fixed (byte* ptr = array2)
					{
						bool urlCacheEntryInfoW = UnsafeNclNativeMethods.UnsafeWinInetCache.GetUrlCacheEntryInfoW(entry.Key, ptr, ref num);
						if (urlCacheEntryInfoW)
						{
							array = array2;
							entry.MaxBufferBytes = num;
							_WinInetCache.EntryFixup(entry, (_WinInetCache.EntryBuffer*)ptr, array2);
							entry.Error = _WinInetCache.Status.Success;
							return entry.Error;
						}
						entry.Error = (_WinInetCache.Status)Marshal.GetLastWin32Error();
						if (entry.Error != _WinInetCache.Status.InsufficientBuffer || array2 != array || num > entry.MaxBufferBytes)
						{
							break;
						}
						array2 = new byte[num];
					}
				}
				finally
				{
					byte* ptr = null;
				}
			}
			return entry.Error;
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x00085E4C File Offset: 0x0008404C
		internal unsafe static SafeUnlockUrlCacheEntryFile LookupFile(_WinInetCache.Entry entry)
		{
			byte[] array = new byte[2048];
			int num = array.Length;
			SafeUnlockUrlCacheEntryFile safeUnlockUrlCacheEntryFile = null;
			try
			{
				for (;;)
				{
					try
					{
						fixed (byte* ptr = array)
						{
							entry.Error = SafeUnlockUrlCacheEntryFile.GetAndLockFile(entry.Key, ptr, ref num, out safeUnlockUrlCacheEntryFile);
							if (entry.Error == _WinInetCache.Status.Success)
							{
								entry.MaxBufferBytes = num;
								_WinInetCache.EntryFixup(entry, (_WinInetCache.EntryBuffer*)ptr, array);
								return safeUnlockUrlCacheEntryFile;
							}
							if (entry.Error == _WinInetCache.Status.InsufficientBuffer && num <= entry.MaxBufferBytes)
							{
								array = new byte[num];
								continue;
							}
						}
					}
					finally
					{
						byte* ptr = null;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				if (safeUnlockUrlCacheEntryFile != null)
				{
					safeUnlockUrlCacheEntryFile.Close();
				}
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (entry.Error == _WinInetCache.Status.Success)
				{
					entry.Error = _WinInetCache.Status.InternalError;
				}
			}
			return null;
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x00085F3C File Offset: 0x0008413C
		private unsafe static _WinInetCache.Status EntryFixup(_WinInetCache.Entry entry, _WinInetCache.EntryBuffer* bufferPtr, byte[] buffer)
		{
			bufferPtr->_OffsetExtension = ((bufferPtr->_OffsetExtension == IntPtr.Zero) ? IntPtr.Zero : ((IntPtr)((long)((byte*)((void*)bufferPtr->_OffsetExtension) - (byte*)bufferPtr))));
			bufferPtr->_OffsetFileName = ((bufferPtr->_OffsetFileName == IntPtr.Zero) ? IntPtr.Zero : ((IntPtr)((long)((byte*)((void*)bufferPtr->_OffsetFileName) - (byte*)bufferPtr))));
			bufferPtr->_OffsetHeaderInfo = ((bufferPtr->_OffsetHeaderInfo == IntPtr.Zero) ? IntPtr.Zero : ((IntPtr)((long)((byte*)((void*)bufferPtr->_OffsetHeaderInfo) - (byte*)bufferPtr))));
			bufferPtr->_OffsetSourceUrlName = ((bufferPtr->_OffsetSourceUrlName == IntPtr.Zero) ? IntPtr.Zero : ((IntPtr)((long)((byte*)((void*)bufferPtr->_OffsetSourceUrlName) - (byte*)bufferPtr))));
			entry.Info = *bufferPtr;
			entry.OriginalUrl = _WinInetCache.GetEntryBufferString((void*)bufferPtr, (int)bufferPtr->_OffsetSourceUrlName);
			entry.Filename = _WinInetCache.GetEntryBufferString((void*)bufferPtr, (int)bufferPtr->_OffsetFileName);
			entry.FileExt = _WinInetCache.GetEntryBufferString((void*)bufferPtr, (int)bufferPtr->_OffsetExtension);
			return _WinInetCache.GetEntryHeaders(entry, bufferPtr, buffer);
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x00086074 File Offset: 0x00084274
		internal static _WinInetCache.Status CreateFileName(_WinInetCache.Entry entry)
		{
			entry.Error = _WinInetCache.Status.Success;
			StringBuilder stringBuilder = new StringBuilder(260);
			if (UnsafeNclNativeMethods.UnsafeWinInetCache.CreateUrlCacheEntryW(entry.Key, entry.OptionalLength, entry.FileExt, stringBuilder, 0))
			{
				entry.Filename = stringBuilder.ToString();
				return _WinInetCache.Status.Success;
			}
			entry.Error = (_WinInetCache.Status)Marshal.GetLastWin32Error();
			return entry.Error;
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x000860D0 File Offset: 0x000842D0
		internal unsafe static _WinInetCache.Status Commit(_WinInetCache.Entry entry)
		{
			string text = entry.MetaInfo;
			if (text == null)
			{
				text = string.Empty;
			}
			if (text.Length + entry.Key.Length + entry.Filename.Length + ((entry.OriginalUrl == null) ? 0 : entry.OriginalUrl.Length) > entry.MaxBufferBytes / 2)
			{
				entry.Error = _WinInetCache.Status.InsufficientBuffer;
				return entry.Error;
			}
			entry.Error = _WinInetCache.Status.Success;
			fixed (string text2 = text)
			{
				char* ptr = text2;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				byte* headerInfo = (byte*)((text.Length == 0) ? null : ptr);
				if (!UnsafeNclNativeMethods.UnsafeWinInetCache.CommitUrlCacheEntryW(entry.Key, entry.Filename, entry.Info.ExpireTime, entry.Info.LastModifiedTime, entry.Info.EntryType, headerInfo, text.Length, null, entry.OriginalUrl))
				{
					entry.Error = (_WinInetCache.Status)Marshal.GetLastWin32Error();
				}
			}
			return entry.Error;
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x000861B8 File Offset: 0x000843B8
		internal static _WinInetCache.Status Update(_WinInetCache.Entry newEntry, _WinInetCache.Entry_FC attributes)
		{
			/*
An exception occurred when decompiling this method (06001C3B)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Net.Cache._WinInetCache/Status System.Net.Cache._WinInetCache::Update(System.Net.Cache._WinInetCache/Entry,System.Net.Cache._WinInetCache/Entry_FC)

 ---> System.NotSupportedException: ICSharpCode.Decompiler.ILAst.ILFixedStatement
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.Exit(ILNode node, HashSet`1 visitedNodes) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 365
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.Enter(ILNode node, HashSet`1 visitedNodes) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 240
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.Enter(ILNode node, HashSet`1 visitedNodes) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 249
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.TrySimplifyGoto(ILExpression gotoExpr) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 193
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.RemoveGotosCore(ILBlock method) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 79
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.RemoveGotos(DecompilerContext context, ILBlock method) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 51
   at ICSharpCode.Decompiler.ILAst.GotoRemoval.RemoveRedundantCode(ILBlock method, DecompilerContext context) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\GotoRemoval.cs:line 172
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 401
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x00086404 File Offset: 0x00084604
		internal static _WinInetCache.Status Remove(_WinInetCache.Entry entry)
		{
			entry.Error = _WinInetCache.Status.Success;
			if (!UnsafeNclNativeMethods.UnsafeWinInetCache.DeleteUrlCacheEntryW(entry.Key))
			{
				entry.Error = (_WinInetCache.Status)Marshal.GetLastWin32Error();
			}
			return entry.Error;
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x0008642C File Offset: 0x0008462C
		private unsafe static string GetEntryBufferString(void* bufferPtr, int offset)
		{
			if (offset == 0)
			{
				return null;
			}
			IntPtr ptr = new IntPtr((void*)((byte*)bufferPtr + offset));
			return Marshal.PtrToStringUni(ptr);
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x00086450 File Offset: 0x00084650
		private unsafe static _WinInetCache.Status GetEntryHeaders(_WinInetCache.Entry entry, _WinInetCache.EntryBuffer* bufferPtr, byte[] buffer)
		{
			entry.Error = _WinInetCache.Status.Success;
			entry.MetaInfo = null;
			if (bufferPtr->_OffsetHeaderInfo == IntPtr.Zero || bufferPtr->HeaderInfoChars == 0 || (bufferPtr->EntryType & _WinInetCache.EntryType.UrlHistory) != (_WinInetCache.EntryType)0)
			{
				return _WinInetCache.Status.Success;
			}
			int num = bufferPtr->HeaderInfoChars + (int)bufferPtr->_OffsetHeaderInfo / 2;
			if (num * 2 > entry.MaxBufferBytes)
			{
				num = entry.MaxBufferBytes / 2;
			}
			while (*(ushort*)(bufferPtr + (IntPtr)(num - 1) * 2 / (IntPtr)sizeof(_WinInetCache.EntryBuffer)) == 0)
			{
				num--;
			}
			entry.MetaInfo = Encoding.Unicode.GetString(buffer, (int)bufferPtr->_OffsetHeaderInfo, (num - (int)bufferPtr->_OffsetHeaderInfo / 2) * 2);
			return entry.Error;
		}

		// Token: 0x04001B75 RID: 7029
		private const int c_CharSz = 2;

		// Token: 0x020007B1 RID: 1969
		[Flags]
		internal enum EntryType
		{
			// Token: 0x040033F7 RID: 13303
			NormalEntry = 65,
			// Token: 0x040033F8 RID: 13304
			StickyEntry = 68,
			// Token: 0x040033F9 RID: 13305
			Edited = 8,
			// Token: 0x040033FA RID: 13306
			TrackOffline = 16,
			// Token: 0x040033FB RID: 13307
			TrackOnline = 32,
			// Token: 0x040033FC RID: 13308
			Sparse = 65536,
			// Token: 0x040033FD RID: 13309
			Cookie = 1048576,
			// Token: 0x040033FE RID: 13310
			UrlHistory = 2097152
		}

		// Token: 0x020007B2 RID: 1970
		[Flags]
		internal enum Entry_FC
		{
			// Token: 0x04003400 RID: 13312
			None = 0,
			// Token: 0x04003401 RID: 13313
			Attribute = 4,
			// Token: 0x04003402 RID: 13314
			Hitrate = 16,
			// Token: 0x04003403 RID: 13315
			Modtime = 64,
			// Token: 0x04003404 RID: 13316
			Exptime = 128,
			// Token: 0x04003405 RID: 13317
			Acctime = 256,
			// Token: 0x04003406 RID: 13318
			Synctime = 512,
			// Token: 0x04003407 RID: 13319
			Headerinfo = 1024,
			// Token: 0x04003408 RID: 13320
			ExemptDelta = 2048
		}

		// Token: 0x020007B3 RID: 1971
		internal enum Status
		{
			// Token: 0x0400340A RID: 13322
			Success,
			// Token: 0x0400340B RID: 13323
			InsufficientBuffer = 122,
			// Token: 0x0400340C RID: 13324
			FileNotFound = 2,
			// Token: 0x0400340D RID: 13325
			NoMoreItems = 259,
			// Token: 0x0400340E RID: 13326
			NotEnoughStorage = 8,
			// Token: 0x0400340F RID: 13327
			SharingViolation = 32,
			// Token: 0x04003410 RID: 13328
			InvalidParameter = 87,
			// Token: 0x04003411 RID: 13329
			Warnings = 16777216,
			// Token: 0x04003412 RID: 13330
			FatalErrors = 16781312,
			// Token: 0x04003413 RID: 13331
			CorruptedHeaders,
			// Token: 0x04003414 RID: 13332
			InternalError
		}

		// Token: 0x020007B4 RID: 1972
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		internal struct FILETIME
		{
			// Token: 0x06004313 RID: 17171 RVA: 0x00118E0A File Offset: 0x0011700A
			public FILETIME(long time)
			{
				this.Low = (uint)time;
				this.High = (uint)(time >> 32);
			}

			// Token: 0x06004314 RID: 17172 RVA: 0x00118E1F File Offset: 0x0011701F
			public long ToLong()
			{
				return (long)((ulong)this.High << 32 | (ulong)this.Low);
			}

			// Token: 0x17000F39 RID: 3897
			// (get) Token: 0x06004315 RID: 17173 RVA: 0x00118E33 File Offset: 0x00117033
			public bool IsNull
			{
				get
				{
					return this.Low == 0U && this.High == 0U;
				}
			}

			// Token: 0x04003415 RID: 13333
			public uint Low;

			// Token: 0x04003416 RID: 13334
			public uint High;

			// Token: 0x04003417 RID: 13335
			public static readonly _WinInetCache.FILETIME Zero = new _WinInetCache.FILETIME(0L);
		}

		// Token: 0x020007B5 RID: 1973
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		internal struct EntryBuffer
		{
			// Token: 0x04003418 RID: 13336
			public static int MarshalSize = Marshal.SizeOf(typeof(_WinInetCache.EntryBuffer));

			// Token: 0x04003419 RID: 13337
			public int StructSize;

			// Token: 0x0400341A RID: 13338
			public IntPtr _OffsetSourceUrlName;

			// Token: 0x0400341B RID: 13339
			public IntPtr _OffsetFileName;

			// Token: 0x0400341C RID: 13340
			public _WinInetCache.EntryType EntryType;

			// Token: 0x0400341D RID: 13341
			public int UseCount;

			// Token: 0x0400341E RID: 13342
			public int HitRate;

			// Token: 0x0400341F RID: 13343
			public int SizeLow;

			// Token: 0x04003420 RID: 13344
			public int SizeHigh;

			// Token: 0x04003421 RID: 13345
			public _WinInetCache.FILETIME LastModifiedTime;

			// Token: 0x04003422 RID: 13346
			public _WinInetCache.FILETIME ExpireTime;

			// Token: 0x04003423 RID: 13347
			public _WinInetCache.FILETIME LastAccessTime;

			// Token: 0x04003424 RID: 13348
			public _WinInetCache.FILETIME LastSyncTime;

			// Token: 0x04003425 RID: 13349
			public IntPtr _OffsetHeaderInfo;

			// Token: 0x04003426 RID: 13350
			public int HeaderInfoChars;

			// Token: 0x04003427 RID: 13351
			public IntPtr _OffsetExtension;

			// Token: 0x04003428 RID: 13352
			public _WinInetCache.EntryBuffer.Rsv U;

			// Token: 0x0200091D RID: 2333
			[StructLayout(LayoutKind.Explicit)]
			public struct Rsv
			{
				// Token: 0x04003D8A RID: 15754
				[FieldOffset(0)]
				public int ExemptDelta;

				// Token: 0x04003D8B RID: 15755
				[FieldOffset(0)]
				public int Reserved;
			}
		}

		// Token: 0x020007B6 RID: 1974
		internal class Entry
		{
			// Token: 0x06004318 RID: 17176 RVA: 0x00118E6C File Offset: 0x0011706C
			public Entry(string key, int maxHeadersSize)
			{
				this.Key = key;
				this.MaxBufferBytes = maxHeadersSize;
				if (maxHeadersSize != 2147483647 && 2147483647 - (key.Length + _WinInetCache.EntryBuffer.MarshalSize + 1024) * 2 > maxHeadersSize)
				{
					this.MaxBufferBytes += (key.Length + _WinInetCache.EntryBuffer.MarshalSize + 1024) * 2;
				}
				this.Info.EntryType = _WinInetCache.EntryType.NormalEntry;
			}

			// Token: 0x04003429 RID: 13353
			public const int DefaultBufferSize = 2048;

			// Token: 0x0400342A RID: 13354
			public _WinInetCache.Status Error;

			// Token: 0x0400342B RID: 13355
			public string Key;

			// Token: 0x0400342C RID: 13356
			public string Filename;

			// Token: 0x0400342D RID: 13357
			public string FileExt;

			// Token: 0x0400342E RID: 13358
			public int OptionalLength;

			// Token: 0x0400342F RID: 13359
			public string OriginalUrl;

			// Token: 0x04003430 RID: 13360
			public string MetaInfo;

			// Token: 0x04003431 RID: 13361
			public int MaxBufferBytes;

			// Token: 0x04003432 RID: 13362
			public _WinInetCache.EntryBuffer Info;
		}
	}
}
