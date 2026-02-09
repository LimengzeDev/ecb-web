using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x02000154 RID: 340
	internal abstract class AccessorMapping : Mapping
	{
		// Token: 0x060017A0 RID: 6048 RVA: 0x000680AC File Offset: 0x000662AC
		internal AccessorMapping()
		{
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x000680B4 File Offset: 0x000662B4
		protected AccessorMapping(AccessorMapping mapping) : base(mapping)
		{
			this.typeDesc = mapping.typeDesc;
			this.attribute = mapping.attribute;
			this.elements = mapping.elements;
			this.sortedElements = mapping.sortedElements;
			this.text = mapping.text;
			this.choiceIdentifier = mapping.choiceIdentifier;
			this.xmlns = mapping.xmlns;
			this.ignore = mapping.ignore;
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x060017A2 RID: 6050 RVA: 0x00068128 File Offset: 0x00066328
		internal bool IsAttribute
		{
			get
			{
				return this.attribute != null;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060017A3 RID: 6051 RVA: 0x00068133 File Offset: 0x00066333
		internal bool IsText
		{
			get
			{
				return this.text != null && (this.elements == null || this.elements.Length == 0);
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x060017A4 RID: 6052 RVA: 0x00068153 File Offset: 0x00066353
		internal bool IsParticle
		{
			get
			{
				return this.elements != null && this.elements.Length != 0;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x060017A5 RID: 6053 RVA: 0x00068169 File Offset: 0x00066369
		// (set) Token: 0x060017A6 RID: 6054 RVA: 0x00068171 File Offset: 0x00066371
		internal TypeDesc TypeDesc
		{
			get
			{
				return this.typeDesc;
			}
			set
			{
				this.typeDesc = value;
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x060017A7 RID: 6055 RVA: 0x0006817A File Offset: 0x0006637A
		// (set) Token: 0x060017A8 RID: 6056 RVA: 0x00068182 File Offset: 0x00066382
		internal AttributeAccessor Attribute
		{
			get
			{
				return this.attribute;
			}
			set
			{
				this.attribute = value;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x060017A9 RID: 6057 RVA: 0x0006818B File Offset: 0x0006638B
		// (set) Token: 0x060017AA RID: 6058 RVA: 0x00068193 File Offset: 0x00066393
		internal ElementAccessor[] Elements
		{
			get
			{
				return this.elements;
			}
			set
			{
				this.elements = value;
				this.sortedElements = null;
			}
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x000681A3 File Offset: 0x000663A3
		internal static void SortMostToLeastDerived(ElementAccessor[] elements)
		{
			Array.Sort(elements, new AccessorMapping.AccessorComparer());
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x060017AC RID: 6060 RVA: 0x000681B0 File Offset: 0x000663B0
		internal ElementAccessor[] ElementsSortedByDerivation
		{
			get
			{
				if (this.sortedElements != null)
				{
					return this.sortedElements;
				}
				if (this.elements == null)
				{
					return null;
				}
				this.sortedElements = new ElementAccessor[this.elements.Length];
				Array.Copy(this.elements, 0, this.sortedElements, 0, this.elements.Length);
				AccessorMapping.SortMostToLeastDerived(this.sortedElements);
				return this.sortedElements;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x060017AD RID: 6061 RVA: 0x00068215 File Offset: 0x00066415
		// (set) Token: 0x060017AE RID: 6062 RVA: 0x0006821D File Offset: 0x0006641D
		internal TextAccessor Text
		{
			get
			{
				return this.text;
			}
			set
			{
				this.text = value;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x060017AF RID: 6063 RVA: 0x00068226 File Offset: 0x00066426
		// (set) Token: 0x060017B0 RID: 6064 RVA: 0x0006822E File Offset: 0x0006642E
		internal ChoiceIdentifierAccessor ChoiceIdentifier
		{
			get
			{
				return this.choiceIdentifier;
			}
			set
			{
				this.choiceIdentifier = value;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x00068237 File Offset: 0x00066437
		// (set) Token: 0x060017B2 RID: 6066 RVA: 0x0006823F File Offset: 0x0006643F
		internal XmlnsAccessor Xmlns
		{
			get
			{
				return this.xmlns;
			}
			set
			{
				this.xmlns = value;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x00068248 File Offset: 0x00066448
		// (set) Token: 0x060017B4 RID: 6068 RVA: 0x00068250 File Offset: 0x00066450
		internal bool Ignore
		{
			get
			{
				return this.ignore;
			}
			set
			{
				this.ignore = value;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x00068259 File Offset: 0x00066459
		internal Accessor Accessor
		{
			get
			{
				if (this.xmlns != null)
				{
					return this.xmlns;
				}
				if (this.attribute != null)
				{
					return this.attribute;
				}
				if (this.elements != null && this.elements.Length != 0)
				{
					return this.elements[0];
				}
				return this.text;
			}
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x0006829C File Offset: 0x0006649C
		private static bool IsNeedNullableMember(ElementAccessor element)
		{
			if (element.Mapping is ArrayMapping)
			{
				ArrayMapping arrayMapping = (ArrayMapping)element.Mapping;
				return arrayMapping.Elements != null && arrayMapping.Elements.Length == 1 && AccessorMapping.IsNeedNullableMember(arrayMapping.Elements[0]);
			}
			return element.IsNullable && element.Mapping.TypeDesc.IsValueType;
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060017B7 RID: 6071 RVA: 0x000682FF File Offset: 0x000664FF
		internal bool IsNeedNullable
		{
			get
			{
				return this.xmlns == null && this.attribute == null && (this.elements != null && this.elements.Length == 1) && AccessorMapping.IsNeedNullableMember(this.elements[0]);
			}
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x00068338 File Offset: 0x00066538
		internal static bool ElementsMatch(ElementAccessor[] a, ElementAccessor[] b)
		{
			if (a == null)
			{
				return b == null;
			}
			if (b == null)
			{
				return false;
			}
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i].Name != b[i].Name || a[i].Namespace != b[i].Namespace || a[i].Form != b[i].Form || a[i].IsNullable != b[i].IsNullable)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x000683C4 File Offset: 0x000665C4
		internal bool Match(AccessorMapping mapping)
		{
			if (this.Elements != null && this.Elements.Length != 0)
			{
				if (!AccessorMapping.ElementsMatch(this.Elements, mapping.Elements))
				{
					return false;
				}
				if (this.Text == null)
				{
					return mapping.Text == null;
				}
			}
			if (this.Attribute != null)
			{
				return mapping.Attribute != null && (this.Attribute.Name == mapping.Attribute.Name && this.Attribute.Namespace == mapping.Attribute.Namespace) && this.Attribute.Form == mapping.Attribute.Form;
			}
			if (this.Text != null)
			{
				return mapping.Text != null;
			}
			return mapping.Accessor == null;
		}

		// Token: 0x04000AF2 RID: 2802
		private TypeDesc typeDesc;

		// Token: 0x04000AF3 RID: 2803
		private AttributeAccessor attribute;

		// Token: 0x04000AF4 RID: 2804
		private ElementAccessor[] elements;

		// Token: 0x04000AF5 RID: 2805
		private ElementAccessor[] sortedElements;

		// Token: 0x04000AF6 RID: 2806
		private TextAccessor text;

		// Token: 0x04000AF7 RID: 2807
		private ChoiceIdentifierAccessor choiceIdentifier;

		// Token: 0x04000AF8 RID: 2808
		private XmlnsAccessor xmlns;

		// Token: 0x04000AF9 RID: 2809
		private bool ignore;

		// Token: 0x0200047A RID: 1146
		internal class AccessorComparer : IComparer
		{
			// Token: 0x060030C6 RID: 12486 RVA: 0x0011DAA0 File Offset: 0x0011BCA0
			public int Compare(object o1, object o2)
			{
				if (o1 == o2)
				{
					return 0;
				}
				Accessor accessor = (Accessor)o1;
				Accessor accessor2 = (Accessor)o2;
				int weight = accessor.Mapping.TypeDesc.Weight;
				int weight2 = accessor2.Mapping.TypeDesc.Weight;
				if (weight == weight2)
				{
					return 0;
				}
				if (weight < weight2)
				{
					return 1;
				}
				return -1;
			}
		}
	}
}
