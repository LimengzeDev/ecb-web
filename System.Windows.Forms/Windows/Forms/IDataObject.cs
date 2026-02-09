using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x0200027D RID: 637
	[ComVisible(true)]
	public interface IDataObject
	{
		// Token: 0x0600264C RID: 9804
		object GetData(string format, bool autoConvert);

		// Token: 0x0600264D RID: 9805
		object GetData(string format);

		// Token: 0x0600264E RID: 9806
		object GetData(Type format);

		// Token: 0x0600264F RID: 9807
		void SetData(string format, bool autoConvert, object data);

		// Token: 0x06002650 RID: 9808
		void SetData(string format, object data);

		// Token: 0x06002651 RID: 9809
		void SetData(Type format, object data);

		// Token: 0x06002652 RID: 9810
		void SetData(object data);

		// Token: 0x06002653 RID: 9811
		bool GetDataPresent(string format, bool autoConvert);

		// Token: 0x06002654 RID: 9812
		bool GetDataPresent(string format);

		// Token: 0x06002655 RID: 9813
		bool GetDataPresent(Type format);

		// Token: 0x06002656 RID: 9814
		string[] GetFormats(bool autoConvert);

		// Token: 0x06002657 RID: 9815
		string[] GetFormats();
	}
}
