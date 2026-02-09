using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002F3 RID: 755
	internal class ImageListDesigner : ComponentDesigner
	{
		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x000B6A8D File Offset: 0x000B4C8D
		// (set) Token: 0x06001E1F RID: 7711 RVA: 0x000B6A9A File Offset: 0x000B4C9A
		private ColorDepth ColorDepth
		{
			get
			{
				return this.ImageList.ColorDepth;
			}
			set
			{
				this.ImageList.Images.Clear();
				this.ImageList.ColorDepth = value;
				this.Images.PopulateHandle();
			}
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x000B6AC3 File Offset: 0x000B4CC3
		private bool ShouldSerializeColorDepth()
		{
			return this.Images.Count == 0;
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001E21 RID: 7713 RVA: 0x000B6AD3 File Offset: 0x000B4CD3
		private ImageListDesigner.OriginalImageCollection Images
		{
			get
			{
				if (this.originalImageCollection == null)
				{
					this.originalImageCollection = new ImageListDesigner.OriginalImageCollection(this);
				}
				return this.originalImageCollection;
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x000B6AEF File Offset: 0x000B4CEF
		internal ImageList ImageList
		{
			get
			{
				return (ImageList)base.Component;
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x000B6AFC File Offset: 0x000B4CFC
		// (set) Token: 0x06001E24 RID: 7716 RVA: 0x000B6B09 File Offset: 0x000B4D09
		private Size ImageSize
		{
			get
			{
				return this.ImageList.ImageSize;
			}
			set
			{
				this.ImageList.Images.Clear();
				this.ImageList.ImageSize = value;
				this.Images.PopulateHandle();
			}
		}

		// Token: 0x06001E25 RID: 7717 RVA: 0x000B6AC3 File Offset: 0x000B4CC3
		private bool ShouldSerializeImageSize()
		{
			return this.Images.Count == 0;
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x000B6B32 File Offset: 0x000B4D32
		// (set) Token: 0x06001E27 RID: 7719 RVA: 0x000B6B3F File Offset: 0x000B4D3F
		private Color TransparentColor
		{
			get
			{
				return this.ImageList.TransparentColor;
			}
			set
			{
				this.ImageList.Images.Clear();
				this.ImageList.TransparentColor = value;
				this.Images.PopulateHandle();
			}
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x000B6B68 File Offset: 0x000B4D68
		private bool ShouldSerializeTransparentColor()
		{
			return !this.TransparentColor.Equals(Color.LightGray);
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001E29 RID: 7721 RVA: 0x000B6B96 File Offset: 0x000B4D96
		// (set) Token: 0x06001E2A RID: 7722 RVA: 0x000B6BA3 File Offset: 0x000B4DA3
		private ImageListStreamer ImageStream
		{
			get
			{
				return this.ImageList.ImageStream;
			}
			set
			{
				this.ImageList.ImageStream = value;
				this.Images.ReloadFromImageList();
			}
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x000B6BBC File Offset: 0x000B4DBC
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			string[] array = new string[]
			{
				"ColorDepth",
				"ImageSize",
				"ImageStream",
				"TransparentColor"
			};
			Attribute[] attributes = new Attribute[0];
			for (int i = 0; i < array.Length; i++)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)properties[array[i]];
				if (propertyDescriptor != null)
				{
					properties[array[i]] = TypeDescriptor.CreateProperty(typeof(ImageListDesigner), propertyDescriptor, attributes);
				}
			}
			PropertyDescriptor propertyDescriptor2 = (PropertyDescriptor)properties["Images"];
			if (propertyDescriptor2 != null)
			{
				Attribute[] array2 = new Attribute[propertyDescriptor2.Attributes.Count];
				propertyDescriptor2.Attributes.CopyTo(array2, 0);
				properties["Images"] = TypeDescriptor.CreateProperty(typeof(ImageListDesigner), "Images", typeof(ImageListDesigner.OriginalImageCollection), array2);
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x000B6C9A File Offset: 0x000B4E9A
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				if (this._actionLists == null)
				{
					this._actionLists = new DesignerActionListCollection();
					this._actionLists.Add(new ImageListActionList(this));
				}
				return this._actionLists;
			}
		}

		// Token: 0x040017C1 RID: 6081
		private ImageListDesigner.OriginalImageCollection originalImageCollection;

		// Token: 0x040017C2 RID: 6082
		private DesignerActionListCollection _actionLists;

		// Token: 0x0200057F RID: 1407
		[Editor("System.Windows.Forms.Design.ImageCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		internal class OriginalImageCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x0600324B RID: 12875 RVA: 0x001103B2 File Offset: 0x0010E5B2
			internal OriginalImageCollection(ImageListDesigner owner)
			{
				this.owner = owner;
				this.ReloadFromImageList();
			}

			// Token: 0x0600324C RID: 12876 RVA: 0x00003937 File Offset: 0x00001B37
			private void AssertInvariant()
			{
			}

			// Token: 0x170009E2 RID: 2530
			// (get) Token: 0x0600324D RID: 12877 RVA: 0x001103D2 File Offset: 0x0010E5D2
			public int Count
			{
				get
				{
					this.AssertInvariant();
					return this.list.Count;
				}
			}

			// Token: 0x170009E3 RID: 2531
			// (get) Token: 0x0600324E RID: 12878 RVA: 0x00004443 File Offset: 0x00002643
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170009E4 RID: 2532
			// (get) Token: 0x0600324F RID: 12879 RVA: 0x00004443 File Offset: 0x00002643
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170009E5 RID: 2533
			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public ImageListImage this[int index]
			{
				get
				{
					if (index < 0 || index >= this.Count)
					{
						throw new ArgumentOutOfRangeException(SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					return (ImageListImage)this.list[index];
				}
				set
				{
					if (index < 0 || index >= this.Count)
					{
						throw new ArgumentOutOfRangeException(SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (value == null)
					{
						throw new ArgumentException(SR.GetString("InvalidArgument", new object[]
						{
							"value",
							"null"
						}));
					}
					this.AssertInvariant();
					this.list[index] = value;
					this.RecreateHandle();
				}
			}

			// Token: 0x170009E6 RID: 2534
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					if (value is ImageListImage)
					{
						this[index] = (ImageListImage)value;
						return;
					}
					throw new ArgumentException(SR.GetString("ImageListDesignerBadImageListImage", new object[]
					{
						"value"
					}));
				}
			}

			// Token: 0x06003254 RID: 12884 RVA: 0x00110507 File Offset: 0x0010E707
			public void SetKeyName(int index, string name)
			{
				this[index].Name = name;
				this.owner.ImageList.Images.SetKeyName(index, name);
			}

			// Token: 0x06003255 RID: 12885 RVA: 0x00110530 File Offset: 0x0010E730
			public int Add(ImageListImage value)
			{
				int result = this.list.Add(value);
				if (value.Name != null)
				{
					this.owner.ImageList.Images.Add(value.Name, value.Image);
				}
				else
				{
					this.owner.ImageList.Images.Add(value.Image);
				}
				return result;
			}

			// Token: 0x06003256 RID: 12886 RVA: 0x00110594 File Offset: 0x0010E794
			public void AddRange(ImageListImage[] values)
			{
				if (values == null)
				{
					throw new ArgumentNullException("values");
				}
				foreach (ImageListImage imageListImage in values)
				{
					if (imageListImage != null)
					{
						this.Add(imageListImage);
					}
				}
			}

			// Token: 0x06003257 RID: 12887 RVA: 0x001105CE File Offset: 0x0010E7CE
			int IList.Add(object value)
			{
				if (value is ImageListImage)
				{
					return this.Add((ImageListImage)value);
				}
				throw new ArgumentException(SR.GetString("ImageListDesignerBadImageListImage", new object[]
				{
					"value"
				}));
			}

			// Token: 0x06003258 RID: 12888 RVA: 0x00110604 File Offset: 0x0010E804
			internal void ReloadFromImageList()
			{
				this.list.Clear();
				StringCollection keys = this.owner.ImageList.Images.Keys;
				for (int i = 0; i < this.owner.ImageList.Images.Count; i++)
				{
					this.list.Add(new ImageListImage((Bitmap)this.owner.ImageList.Images[i], keys[i]));
				}
			}

			// Token: 0x06003259 RID: 12889 RVA: 0x00110685 File Offset: 0x0010E885
			public void Clear()
			{
				this.AssertInvariant();
				this.list.Clear();
				this.owner.ImageList.Images.Clear();
			}

			// Token: 0x0600325A RID: 12890 RVA: 0x001106AD File Offset: 0x0010E8AD
			public bool Contains(ImageListImage value)
			{
				return this.list.Contains(value.Image);
			}

			// Token: 0x0600325B RID: 12891 RVA: 0x001106C0 File Offset: 0x0010E8C0
			bool IList.Contains(object value)
			{
				return value is ImageListImage && this.Contains((ImageListImage)value);
			}

			// Token: 0x0600325C RID: 12892 RVA: 0x001106D8 File Offset: 0x0010E8D8
			public IEnumerator GetEnumerator()
			{
				return this.list.GetEnumerator();
			}

			// Token: 0x0600325D RID: 12893 RVA: 0x001106E5 File Offset: 0x0010E8E5
			public int IndexOf(Image value)
			{
				return this.list.IndexOf(value);
			}

			// Token: 0x0600325E RID: 12894 RVA: 0x001106F3 File Offset: 0x0010E8F3
			int IList.IndexOf(object value)
			{
				if (value is Image)
				{
					return this.IndexOf((Image)value);
				}
				return -1;
			}

			// Token: 0x0600325F RID: 12895 RVA: 0x0000C588 File Offset: 0x0000A788
			void IList.Insert(int index, object value)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003260 RID: 12896 RVA: 0x0011070C File Offset: 0x0010E90C
			internal void PopulateHandle()
			{
				for (int i = 0; i < this.list.Count; i++)
				{
					ImageListImage imageListImage = (ImageListImage)this.list[i];
					this.owner.ImageList.Images.Add(imageListImage.Name, imageListImage.Image);
				}
			}

			// Token: 0x06003261 RID: 12897 RVA: 0x00110762 File Offset: 0x0010E962
			private void RecreateHandle()
			{
				this.owner.ImageList.Images.Clear();
				this.PopulateHandle();
			}

			// Token: 0x06003262 RID: 12898 RVA: 0x0011077F File Offset: 0x0010E97F
			public void Remove(Image value)
			{
				this.AssertInvariant();
				this.list.Remove(value);
				this.RecreateHandle();
			}

			// Token: 0x06003263 RID: 12899 RVA: 0x00110799 File Offset: 0x0010E999
			void IList.Remove(object value)
			{
				if (value is Image)
				{
					this.Remove((Image)value);
				}
			}

			// Token: 0x06003264 RID: 12900 RVA: 0x001107B0 File Offset: 0x0010E9B0
			public void RemoveAt(int index)
			{
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException(SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.AssertInvariant();
				this.list.RemoveAt(index);
				this.RecreateHandle();
			}

			// Token: 0x170009E7 RID: 2535
			// (get) Token: 0x06003265 RID: 12901 RVA: 0x0011080F File Offset: 0x0010EA0F
			int ICollection.Count
			{
				get
				{
					return this.Count;
				}
			}

			// Token: 0x170009E8 RID: 2536
			// (get) Token: 0x06003266 RID: 12902 RVA: 0x00004443 File Offset: 0x00002643
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170009E9 RID: 2537
			// (get) Token: 0x06003267 RID: 12903 RVA: 0x00003598 File Offset: 0x00001798
			object ICollection.SyncRoot
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06003268 RID: 12904 RVA: 0x00110817 File Offset: 0x0010EA17
			void ICollection.CopyTo(Array array, int index)
			{
				this.list.CopyTo(array, index);
			}

			// Token: 0x06003269 RID: 12905 RVA: 0x00110826 File Offset: 0x0010EA26
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x0400218A RID: 8586
			private ImageListDesigner owner;

			// Token: 0x0400218B RID: 8587
			private IList list = new ArrayList();
		}
	}
}
