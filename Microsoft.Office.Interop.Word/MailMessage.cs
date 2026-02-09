using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000169 RID: 361
	[TypeLibType(4288)]
	[Guid("000209BA-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MailMessage
	{
		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x0600122B RID: 4651
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x0600122C RID: 4652
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x0600122D RID: 4653
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600122E RID: 4654
		[DispId(334)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckName();

		// Token: 0x0600122F RID: 4655
		[DispId(335)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001230 RID: 4656
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisplayMoveDialog();

		// Token: 0x06001231 RID: 4657
		[DispId(337)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisplayProperties();

		// Token: 0x06001232 RID: 4658
		[DispId(338)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DisplaySelectNamesDialog();

		// Token: 0x06001233 RID: 4659
		[DispId(339)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Forward();

		// Token: 0x06001234 RID: 4660
		[DispId(340)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GoToNext();

		// Token: 0x06001235 RID: 4661
		[DispId(341)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GoToPrevious();

		// Token: 0x06001236 RID: 4662
		[DispId(342)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reply();

		// Token: 0x06001237 RID: 4663
		[DispId(343)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplyAll();

		// Token: 0x06001238 RID: 4664
		[DispId(344)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleHeader();
	}
}
