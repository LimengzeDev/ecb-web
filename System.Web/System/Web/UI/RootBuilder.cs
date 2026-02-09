using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x020002F5 RID: 757
	public class RootBuilder : TemplateBuilder
	{
		// Token: 0x06002316 RID: 8982 RVA: 0x000550CF File Offset: 0x000532CF
		public RootBuilder()
		{
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x000550CF File Offset: 0x000532CF
		public RootBuilder(TemplateParser parser)
		{
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06002318 RID: 8984 RVA: 0x00072308 File Offset: 0x00070508
		public IDictionary BuiltObjects
		{
			get
			{
				if (this._builtObjects == null)
				{
					this._builtObjects = new Hashtable(RootBuilder.ReferenceKeyComparer.Default);
				}
				return this._builtObjects;
			}
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x00003A85 File Offset: 0x00001C85
		protected internal virtual void OnCodeGenerationComplete()
		{
		}

		// Token: 0x0600231A RID: 8986 RVA: 0x00072328 File Offset: 0x00070528
		internal void SetTypeMapper(MainTagNameToTypeMapper typeMapper)
		{
			this._typeMapper = typeMapper;
		}

		// Token: 0x0600231B RID: 8987 RVA: 0x00072334 File Offset: 0x00070534
		public override Type GetChildControlType(string tagName, IDictionary attribs)
		{
			return this._typeMapper.GetControlType(tagName, attribs, true);
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x00072351 File Offset: 0x00070551
		internal override void PrepareNoCompilePageSupport()
		{
			base.PrepareNoCompilePageSupport();
			this._typeMapper = null;
		}

		// Token: 0x04001C9A RID: 7322
		private MainTagNameToTypeMapper _typeMapper;

		// Token: 0x04001C9B RID: 7323
		private IDictionary _builtObjects;

		// Token: 0x02000987 RID: 2439
		private class ReferenceKeyComparer : IComparer, IEqualityComparer
		{
			// Token: 0x06006A4B RID: 27211 RVA: 0x0017B888 File Offset: 0x00179A88
			bool IEqualityComparer.Equals(object x, object y)
			{
				return x == y;
			}

			// Token: 0x06006A4C RID: 27212 RVA: 0x0017B88E File Offset: 0x00179A8E
			int IEqualityComparer.GetHashCode(object obj)
			{
				return obj.GetHashCode();
			}

			// Token: 0x06006A4D RID: 27213 RVA: 0x0017B896 File Offset: 0x00179A96
			int IComparer.Compare(object x, object y)
			{
				if (x == y)
				{
					return 0;
				}
				if (x == null)
				{
					return -1;
				}
				return 1;
			}

			// Token: 0x040038BC RID: 14524
			internal static readonly RootBuilder.ReferenceKeyComparer Default = new RootBuilder.ReferenceKeyComparer();
		}
	}
}
