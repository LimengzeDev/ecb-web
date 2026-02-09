using System;

namespace NPOI
{
	// Token: 0x0200000C RID: 12
	public abstract class POIXMLRelation
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00003991 File Offset: 0x00001B91
		public POIXMLRelation(string type, string rel, string defaultName, Type cls)
		{
			this._type = type;
			this._relation = rel;
			this._defaultName = defaultName;
			this._cls = cls;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000039B6 File Offset: 0x00001BB6
		public POIXMLRelation(string type, string rel, string defaultName) : this(type, rel, defaultName, null)
		{
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000039C2 File Offset: 0x00001BC2
		public string ContentType
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000039CA File Offset: 0x00001BCA
		public string Relation
		{
			get
			{
				return this._relation;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000039D2 File Offset: 0x00001BD2
		public string DefaultFileName
		{
			get
			{
				return this._defaultName;
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000039DA File Offset: 0x00001BDA
		public string GetFileName(int index)
		{
			if (this._defaultName.IndexOf("#") == -1)
			{
				return this.DefaultFileName;
			}
			return this._defaultName.Replace("#", index.ToString());
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00003A0D File Offset: 0x00001C0D
		public Type RelationClass
		{
			get
			{
				return this._cls;
			}
		}

		// Token: 0x0400001A RID: 26
		protected string _type;

		// Token: 0x0400001B RID: 27
		protected string _relation;

		// Token: 0x0400001C RID: 28
		protected string _defaultName;

		// Token: 0x0400001D RID: 29
		private Type _cls;
	}
}
