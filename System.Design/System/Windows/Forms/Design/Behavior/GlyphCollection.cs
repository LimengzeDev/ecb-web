using System;
using System.Collections;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x02000380 RID: 896
	public class GlyphCollection : CollectionBase
	{
		// Token: 0x060024F5 RID: 9461 RVA: 0x00057940 File Offset: 0x00055B40
		public GlyphCollection()
		{
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x000E5FFC File Offset: 0x000E41FC
		public GlyphCollection(GlyphCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x000E600B File Offset: 0x000E420B
		public GlyphCollection(Glyph[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x170007CB RID: 1995
		public Glyph this[int index]
		{
			get
			{
				return (Glyph)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060024FA RID: 9466 RVA: 0x00057989 File Offset: 0x00055B89
		public int Add(Glyph value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x000E6030 File Offset: 0x000E4230
		public void AddRange(Glyph[] value)
		{
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x060024FC RID: 9468 RVA: 0x000E6058 File Offset: 0x000E4258
		public void AddRange(GlyphCollection value)
		{
			for (int i = 0; i < value.Count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x00057A25 File Offset: 0x00055C25
		public bool Contains(Glyph value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x00057A41 File Offset: 0x00055C41
		public void CopyTo(Glyph[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x00057A17 File Offset: 0x00055C17
		public int IndexOf(Glyph value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x00057A08 File Offset: 0x00055C08
		public void Insert(int index, Glyph value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x00057A33 File Offset: 0x00055C33
		public void Remove(Glyph value)
		{
			base.List.Remove(value);
		}
	}
}
