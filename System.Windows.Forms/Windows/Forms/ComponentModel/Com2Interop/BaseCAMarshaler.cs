using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x0200049F RID: 1183
	internal abstract class BaseCAMarshaler
	{
		// Token: 0x0600503A RID: 20538 RVA: 0x0014C994 File Offset: 0x0014AB94
		protected BaseCAMarshaler(NativeMethods.CA_STRUCT caStruct)
		{
			if (caStruct == null)
			{
				this.count = 0;
			}
			this.count = caStruct.cElems;
			this.caArrayAddress = caStruct.pElems;
		}

		// Token: 0x0600503B RID: 20539 RVA: 0x0014C9C0 File Offset: 0x0014ABC0
		protected override void Finalize()
		{
			try
			{
				if (this.itemArray == null && this.caArrayAddress != IntPtr.Zero)
				{
					object[] items = this.Items;
				}
			}
			catch
			{
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x0600503C RID: 20540
		protected abstract Array CreateArray();

		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x0600503D RID: 20541
		public abstract Type ItemType { get; }

		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x0600503E RID: 20542 RVA: 0x0014CA18 File Offset: 0x0014AC18
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x0600503F RID: 20543 RVA: 0x0014CA20 File Offset: 0x0014AC20
		public virtual object[] Items
		{
			get
			{
				try
				{
					if (this.itemArray == null)
					{
						this.itemArray = this.Get_Items();
					}
				}
				catch (Exception ex)
				{
				}
				return this.itemArray;
			}
		}

		// Token: 0x06005040 RID: 20544
		protected abstract object UnmarshalAndFreeOneItem(IntPtr arrayAddr, int itemIndex);

		// Token: 0x06005041 RID: 20545 RVA: 0x0014CA5C File Offset: 0x0014AC5C
		private object[] Get_Items()
		{
			Array array = new object[this.Count];
			for (int i = 0; i < this.count; i++)
			{
				try
				{
					object obj = this.UnmarshalAndFreeOneItem(this.caArrayAddress, i);
					if (obj != null && this.ItemType.IsInstanceOfType(obj))
					{
						array.SetValue(obj, i);
					}
				}
				catch (Exception ex)
				{
				}
			}
			Marshal.FreeCoTaskMem(this.caArrayAddress);
			this.caArrayAddress = IntPtr.Zero;
			return (object[])array;
		}

		// Token: 0x0400340A RID: 13322
		private static TraceSwitch CAMarshalSwitch = new TraceSwitch("CAMarshal", "BaseCAMarshaler: Debug CA* struct marshaling");

		// Token: 0x0400340B RID: 13323
		private IntPtr caArrayAddress;

		// Token: 0x0400340C RID: 13324
		private int count;

		// Token: 0x0400340D RID: 13325
		private object[] itemArray;
	}
}
