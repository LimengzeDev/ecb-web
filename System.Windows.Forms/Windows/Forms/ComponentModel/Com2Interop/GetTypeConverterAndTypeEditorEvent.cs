using System;
using System.ComponentModel;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004BC RID: 1212
	internal class GetTypeConverterAndTypeEditorEvent : EventArgs
	{
		// Token: 0x06005135 RID: 20789 RVA: 0x001502DA File Offset: 0x0014E4DA
		public GetTypeConverterAndTypeEditorEvent(TypeConverter typeConverter, object typeEditor)
		{
			this.typeEditor = typeEditor;
			this.typeConverter = typeConverter;
		}

		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x06005136 RID: 20790 RVA: 0x001502F0 File Offset: 0x0014E4F0
		// (set) Token: 0x06005137 RID: 20791 RVA: 0x001502F8 File Offset: 0x0014E4F8
		public TypeConverter TypeConverter
		{
			get
			{
				return this.typeConverter;
			}
			set
			{
				this.typeConverter = value;
			}
		}

		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x06005138 RID: 20792 RVA: 0x00150301 File Offset: 0x0014E501
		// (set) Token: 0x06005139 RID: 20793 RVA: 0x00150309 File Offset: 0x0014E509
		public object TypeEditor
		{
			get
			{
				return this.typeEditor;
			}
			set
			{
				this.typeEditor = value;
			}
		}

		// Token: 0x04003454 RID: 13396
		private TypeConverter typeConverter;

		// Token: 0x04003455 RID: 13397
		private object typeEditor;
	}
}
