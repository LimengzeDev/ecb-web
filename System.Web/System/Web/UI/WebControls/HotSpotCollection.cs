using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000432 RID: 1074
	[Editor("System.Web.UI.Design.WebControls.HotSpotCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class HotSpotCollection : StateManagedCollection
	{
		// Token: 0x17000F17 RID: 3863
		public HotSpot this[int index]
		{
			get
			{
				return (HotSpot)((IList)this)[index];
			}
		}

		// Token: 0x0600341E RID: 13342 RVA: 0x000A9A6D File Offset: 0x000A7C6D
		public int Add(HotSpot spot)
		{
			return ((IList)this).Add(spot);
		}

		// Token: 0x0600341F RID: 13343 RVA: 0x000A9A76 File Offset: 0x000A7C76
		protected override object CreateKnownType(int index)
		{
			switch (index)
			{
			case 0:
				return new CircleHotSpot();
			case 1:
				return new RectangleHotSpot();
			case 2:
				return new PolygonHotSpot();
			default:
				throw new ArgumentOutOfRangeException(SR.GetString("HotSpotCollection_InvalidTypeIndex"));
			}
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x000A9AAD File Offset: 0x000A7CAD
		protected override Type[] GetKnownTypes()
		{
			return HotSpotCollection.knownTypes;
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x00095C92 File Offset: 0x00093E92
		public void Insert(int index, HotSpot spot)
		{
			((IList)this).Insert(index, spot);
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x000A9AB4 File Offset: 0x000A7CB4
		protected override void OnValidate(object o)
		{
			base.OnValidate(o);
			if (!(o is HotSpot))
			{
				throw new ArgumentException(SR.GetString("HotSpotCollection_InvalidType"));
			}
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x00095D49 File Offset: 0x00093F49
		public void Remove(HotSpot spot)
		{
			((IList)this).Remove(spot);
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x00095D40 File Offset: 0x00093F40
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06003425 RID: 13349 RVA: 0x000A9AD5 File Offset: 0x000A7CD5
		protected override void SetDirtyObject(object o)
		{
			((HotSpot)o).SetDirty();
		}

		// Token: 0x0400218E RID: 8590
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(CircleHotSpot),
			typeof(RectangleHotSpot),
			typeof(PolygonHotSpot)
		};
	}
}
