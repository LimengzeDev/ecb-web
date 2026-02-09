using System;
using System.Data.ProviderBase;
using System.Runtime.CompilerServices;

namespace System.Data.OleDb
{
	// Token: 0x02000287 RID: 647
	internal sealed class ChapterHandle : WrappedIUnknown
	{
		// Token: 0x0600270E RID: 9998 RVA: 0x00109A0C File Offset: 0x00108E0C
		internal static ChapterHandle CreateChapterHandle(object chapteredRowset, RowBinding binding, int valueOffset)
		{
			if (chapteredRowset == null || IntPtr.Zero == binding.ReadIntPtr(valueOffset))
			{
				return ChapterHandle.DB_NULL_HCHAPTER;
			}
			return new ChapterHandle(chapteredRowset, binding, valueOffset);
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x00109A40 File Offset: 0x00108E40
		internal static ChapterHandle CreateChapterHandle(IntPtr chapter)
		{
			if (IntPtr.Zero == chapter)
			{
				return ChapterHandle.DB_NULL_HCHAPTER;
			}
			return new ChapterHandle(chapter);
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x00109A68 File Offset: 0x00108E68
		private ChapterHandle(IntPtr chapter) : base(null)
		{
			this._chapterHandle = chapter;
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x00109A84 File Offset: 0x00108E84
		private ChapterHandle(object chapteredRowset, RowBinding binding, int valueOffset) : base(chapteredRowset)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				this._chapterHandle = binding.InterlockedExchangePointer(valueOffset);
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06002712 RID: 10002 RVA: 0x00109ACC File Offset: 0x00108ECC
		internal IntPtr HChapter
		{
			get
			{
				return this._chapterHandle;
			}
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x00109AE0 File Offset: 0x00108EE0
		protected override bool ReleaseHandle()
		{
			IntPtr chapterHandle = this._chapterHandle;
			this._chapterHandle = IntPtr.Zero;
			if (IntPtr.Zero != this.handle && IntPtr.Zero != chapterHandle)
			{
				Bid.Trace("<oledb.IChapteredRowset.ReleaseChapter|API|OLEDB> Chapter=%Id\n", chapterHandle);
				OleDbHResult a = NativeOledbWrapper.IChapteredRowsetReleaseChapter(this.handle, chapterHandle);
				Bid.Trace("<oledb.IChapteredRowset.ReleaseChapter|API|OLEDB|RET> %08X{HRESULT}\n", a);
			}
			return base.ReleaseHandle();
		}

		// Token: 0x040019E6 RID: 6630
		internal static readonly ChapterHandle DB_NULL_HCHAPTER = new ChapterHandle(IntPtr.Zero);

		// Token: 0x040019E7 RID: 6631
		private IntPtr _chapterHandle;
	}
}
