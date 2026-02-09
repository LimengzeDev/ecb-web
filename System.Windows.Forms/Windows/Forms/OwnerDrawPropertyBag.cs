using System;
using System.Drawing;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000304 RID: 772
	[Serializable]
	public class OwnerDrawPropertyBag : MarshalByRefObject, ISerializable
	{
		// Token: 0x06002EC6 RID: 11974 RVA: 0x000D9464 File Offset: 0x000D7664
		protected OwnerDrawPropertyBag(SerializationInfo info, StreamingContext context)
		{
			foreach (SerializationEntry serializationEntry in info)
			{
				if (serializationEntry.Name == "Font")
				{
					this.font = (Font)serializationEntry.Value;
				}
				else if (serializationEntry.Name == "ForeColor")
				{
					this.foreColor = (Color)serializationEntry.Value;
				}
				else if (serializationEntry.Name == "BackColor")
				{
					this.backColor = (Color)serializationEntry.Value;
				}
			}
		}

		// Token: 0x06002EC7 RID: 11975 RVA: 0x000D951B File Offset: 0x000D771B
		internal OwnerDrawPropertyBag()
		{
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06002EC8 RID: 11976 RVA: 0x000D9539 File Offset: 0x000D7739
		// (set) Token: 0x06002EC9 RID: 11977 RVA: 0x000D9541 File Offset: 0x000D7741
		public Font Font
		{
			get
			{
				return this.font;
			}
			set
			{
				this.font = value;
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06002ECA RID: 11978 RVA: 0x000D954A File Offset: 0x000D774A
		// (set) Token: 0x06002ECB RID: 11979 RVA: 0x000D9552 File Offset: 0x000D7752
		public Color ForeColor
		{
			get
			{
				return this.foreColor;
			}
			set
			{
				this.foreColor = value;
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06002ECC RID: 11980 RVA: 0x000D955B File Offset: 0x000D775B
		// (set) Token: 0x06002ECD RID: 11981 RVA: 0x000D9563 File Offset: 0x000D7763
		public Color BackColor
		{
			get
			{
				return this.backColor;
			}
			set
			{
				this.backColor = value;
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06002ECE RID: 11982 RVA: 0x000D956C File Offset: 0x000D776C
		internal IntPtr FontHandle
		{
			get
			{
				if (this.fontWrapper == null)
				{
					this.fontWrapper = new Control.FontHandleWrapper(this.Font);
				}
				return this.fontWrapper.Handle;
			}
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x000D9592 File Offset: 0x000D7792
		public virtual bool IsEmpty()
		{
			return this.Font == null && this.foreColor.IsEmpty && this.backColor.IsEmpty;
		}

		// Token: 0x06002ED0 RID: 11984 RVA: 0x000D95B8 File Offset: 0x000D77B8
		public static OwnerDrawPropertyBag Copy(OwnerDrawPropertyBag value)
		{
			object obj = OwnerDrawPropertyBag.internalSyncObject;
			OwnerDrawPropertyBag result;
			lock (obj)
			{
				OwnerDrawPropertyBag ownerDrawPropertyBag = new OwnerDrawPropertyBag();
				if (value == null)
				{
					result = ownerDrawPropertyBag;
				}
				else
				{
					ownerDrawPropertyBag.backColor = value.backColor;
					ownerDrawPropertyBag.foreColor = value.foreColor;
					ownerDrawPropertyBag.Font = value.font;
					result = ownerDrawPropertyBag;
				}
			}
			return result;
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x000D9628 File Offset: 0x000D7828
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			si.AddValue("BackColor", this.BackColor);
			si.AddValue("ForeColor", this.ForeColor);
			si.AddValue("Font", this.Font);
		}

		// Token: 0x04001D49 RID: 7497
		private Font font;

		// Token: 0x04001D4A RID: 7498
		private Color foreColor = Color.Empty;

		// Token: 0x04001D4B RID: 7499
		private Color backColor = Color.Empty;

		// Token: 0x04001D4C RID: 7500
		private Control.FontHandleWrapper fontWrapper;

		// Token: 0x04001D4D RID: 7501
		private static object internalSyncObject = new object();
	}
}
