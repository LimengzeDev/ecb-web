using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020002C5 RID: 709
	[TypeConverter(typeof(ListViewGroupConverter))]
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	[DefaultProperty("Header")]
	[Serializable]
	public sealed class ListViewGroup : ISerializable
	{
		// Token: 0x06002A88 RID: 10888 RVA: 0x000C88A1 File Offset: 0x000C6AA1
		public ListViewGroup() : this(SR.GetString("ListViewGroupDefaultHeader", new object[]
		{
			ListViewGroup.nextHeader++
		}))
		{
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x000C88CE File Offset: 0x000C6ACE
		private ListViewGroup(SerializationInfo info, StreamingContext context) : this()
		{
			this.Deserialize(info, context);
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x000C88DE File Offset: 0x000C6ADE
		public ListViewGroup(string key, string headerText) : this()
		{
			this.name = key;
			this.header = headerText;
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x000C88F4 File Offset: 0x000C6AF4
		public ListViewGroup(string header)
		{
			this.header = header;
			this.id = ListViewGroup.nextID++;
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x000C8916 File Offset: 0x000C6B16
		public ListViewGroup(string header, HorizontalAlignment headerAlignment) : this(header)
		{
			this.headerAlignment = headerAlignment;
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06002A8D RID: 10893 RVA: 0x000C8926 File Offset: 0x000C6B26
		// (set) Token: 0x06002A8E RID: 10894 RVA: 0x000C893C File Offset: 0x000C6B3C
		[SRCategory("CatAppearance")]
		public string Header
		{
			get
			{
				if (this.header != null)
				{
					return this.header;
				}
				return "";
			}
			set
			{
				if (this.header != value)
				{
					this.header = value;
					if (this.listView != null)
					{
						this.listView.RecreateHandleInternal();
					}
				}
			}
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06002A8F RID: 10895 RVA: 0x000C8966 File Offset: 0x000C6B66
		// (set) Token: 0x06002A90 RID: 10896 RVA: 0x000C896E File Offset: 0x000C6B6E
		[DefaultValue(HorizontalAlignment.Left)]
		[SRCategory("CatAppearance")]
		public HorizontalAlignment HeaderAlignment
		{
			get
			{
				return this.headerAlignment;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(HorizontalAlignment));
				}
				if (this.headerAlignment != value)
				{
					this.headerAlignment = value;
					this.UpdateListView();
				}
			}
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x000C89AC File Offset: 0x000C6BAC
		internal int ID
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06002A92 RID: 10898 RVA: 0x000C89B4 File Offset: 0x000C6BB4
		[Browsable(false)]
		public ListView.ListViewItemCollection Items
		{
			get
			{
				if (this.items == null)
				{
					this.items = new ListView.ListViewItemCollection(new ListViewGroupItemCollection(this));
				}
				return this.items;
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06002A93 RID: 10899 RVA: 0x000C89D5 File Offset: 0x000C6BD5
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ListView ListView
		{
			get
			{
				return this.listView;
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06002A94 RID: 10900 RVA: 0x000C89D5 File Offset: 0x000C6BD5
		// (set) Token: 0x06002A95 RID: 10901 RVA: 0x000C89DD File Offset: 0x000C6BDD
		internal ListView ListViewInternal
		{
			get
			{
				return this.listView;
			}
			set
			{
				if (this.listView != value)
				{
					this.listView = value;
				}
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06002A96 RID: 10902 RVA: 0x000C89EF File Offset: 0x000C6BEF
		// (set) Token: 0x06002A97 RID: 10903 RVA: 0x000C89F7 File Offset: 0x000C6BF7
		[SRCategory("CatBehavior")]
		[SRDescription("ListViewGroupNameDescr")]
		[Browsable(true)]
		[DefaultValue("")]
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06002A98 RID: 10904 RVA: 0x000C8A00 File Offset: 0x000C6C00
		// (set) Token: 0x06002A99 RID: 10905 RVA: 0x000C8A08 File Offset: 0x000C6C08
		[SRCategory("CatData")]
		[Localizable(false)]
		[Bindable(true)]
		[SRDescription("ControlTagDescr")]
		[DefaultValue(null)]
		[TypeConverter(typeof(StringConverter))]
		public object Tag
		{
			get
			{
				return this.userData;
			}
			set
			{
				this.userData = value;
			}
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x000C8A14 File Offset: 0x000C6C14
		private void Deserialize(SerializationInfo info, StreamingContext context)
		{
			int num = 0;
			foreach (SerializationEntry serializationEntry in info)
			{
				if (serializationEntry.Name == "Header")
				{
					this.Header = (string)serializationEntry.Value;
				}
				else if (serializationEntry.Name == "HeaderAlignment")
				{
					this.HeaderAlignment = (HorizontalAlignment)serializationEntry.Value;
				}
				else if (serializationEntry.Name == "Tag")
				{
					this.Tag = serializationEntry.Value;
				}
				else if (serializationEntry.Name == "ItemsCount")
				{
					num = (int)serializationEntry.Value;
				}
				else if (serializationEntry.Name == "Name")
				{
					this.Name = (string)serializationEntry.Value;
				}
			}
			if (num > 0)
			{
				ListViewItem[] array = new ListViewItem[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = (ListViewItem)info.GetValue("Item" + i, typeof(ListViewItem));
				}
				this.Items.AddRange(array);
			}
		}

		// Token: 0x06002A9B RID: 10907 RVA: 0x000C8B4C File Offset: 0x000C6D4C
		public override string ToString()
		{
			return this.Header;
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x000C8B54 File Offset: 0x000C6D54
		private void UpdateListView()
		{
			if (this.listView != null && this.listView.IsHandleCreated)
			{
				this.listView.UpdateGroupNative(this);
			}
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x000C8B78 File Offset: 0x000C6D78
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("Header", this.Header);
			info.AddValue("HeaderAlignment", this.HeaderAlignment);
			info.AddValue("Tag", this.Tag);
			if (!string.IsNullOrEmpty(this.Name))
			{
				info.AddValue("Name", this.Name);
			}
			if (this.items != null && this.items.Count > 0)
			{
				info.AddValue("ItemsCount", this.Items.Count);
				for (int i = 0; i < this.Items.Count; i++)
				{
					info.AddValue("Item" + i.ToString(CultureInfo.InvariantCulture), this.Items[i], typeof(ListViewItem));
				}
			}
		}

		// Token: 0x04001255 RID: 4693
		private ListView listView;

		// Token: 0x04001256 RID: 4694
		private int id;

		// Token: 0x04001257 RID: 4695
		private string header;

		// Token: 0x04001258 RID: 4696
		private HorizontalAlignment headerAlignment;

		// Token: 0x04001259 RID: 4697
		private ListView.ListViewItemCollection items;

		// Token: 0x0400125A RID: 4698
		private static int nextID;

		// Token: 0x0400125B RID: 4699
		private static int nextHeader = 1;

		// Token: 0x0400125C RID: 4700
		private object userData;

		// Token: 0x0400125D RID: 4701
		private string name;
	}
}
