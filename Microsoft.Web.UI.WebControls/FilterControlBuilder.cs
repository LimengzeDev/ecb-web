using System;
using System.Collections;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000005 RID: 5
	public abstract class FilterControlBuilder : ControlBuilder
	{
		// Token: 0x06000020 RID: 32
		protected abstract void FillTagTypeTable();

		// Token: 0x06000021 RID: 33 RVA: 0x0000271C File Offset: 0x0000171C
		public FilterControlBuilder()
		{
			this._TagTypeTable = new Hashtable();
			this.FillTagTypeTable();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002740 File Offset: 0x00001740
		public void Add(string tagName, Type type)
		{
			this._TagTypeTable.Add(tagName.ToLower(), type);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002760 File Offset: 0x00001760
		public override Type GetChildControlType(string tagName, IDictionary attribs)
		{
			Type childControlType = base.GetChildControlType(tagName, attribs);
			if (childControlType != null && this._TagTypeTable.ContainsValue(childControlType))
			{
				return childControlType;
			}
			string text = tagName.ToLower();
			int num = text.IndexOf(':');
			if (num >= 0 && num < text.Length + 1)
			{
				text = text.Substring(num + 1, text.Length - num - 1);
			}
			object obj = this._TagTypeTable[text];
			if (obj != null && obj is Type)
			{
				return (Type)obj;
			}
			throw new Exception(string.Format(Util.GetStringResource("InvalidChildTagName"), tagName));
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000027F0 File Offset: 0x000017F0
		public override void AppendLiteralString(string s)
		{
			if (this.AllowLiterals())
			{
				base.AppendLiteralString(s);
				return;
			}
			s = s.Trim();
			if (s != string.Empty)
			{
				throw new Exception(string.Format(Util.GetStringResource("InvalidLiteralString"), s));
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002838 File Offset: 0x00001838
		public virtual bool AllowLiterals()
		{
			return false;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002848 File Offset: 0x00001848
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}

		// Token: 0x04000006 RID: 6
		private Hashtable _TagTypeTable;
	}
}
