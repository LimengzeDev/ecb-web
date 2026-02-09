using System;
using System.Collections.Specialized;
using System.Net.Http.Formatting.Internal;
using System.Net.Http.Properties;
using System.Web.Http;

namespace System.Net.Http.Headers
{
	// Token: 0x0200002A RID: 42
	public class CookieState : ICloneable
	{
		// Token: 0x0600011A RID: 282 RVA: 0x000064B9 File Offset: 0x000046B9
		public CookieState(string name) : this(name, string.Empty)
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000064C7 File Offset: 0x000046C7
		public CookieState(string name, string value)
		{
			this._values = HttpValueCollection.Create();
			base..ctor();
			CookieState.CheckNameFormat(name, "name");
			this._name = name;
			CookieState.CheckValueFormat(value, "value");
			this.Value = value;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000064FE File Offset: 0x000046FE
		public CookieState(string name, NameValueCollection values)
		{
			this._values = HttpValueCollection.Create();
			base..ctor();
			CookieState.CheckNameFormat(name, "name");
			this._name = name;
			if (values == null)
			{
				throw Error.ArgumentNull("values");
			}
			this.Values.Add(values);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000653D File Offset: 0x0000473D
		private CookieState(CookieState source)
		{
			this._values = HttpValueCollection.Create();
			base..ctor();
			this._name = source._name;
			if (source._values != null)
			{
				this.Values.Add(source._values);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00006575 File Offset: 0x00004775
		// (set) Token: 0x0600011F RID: 287 RVA: 0x0000657D File Offset: 0x0000477D
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				CookieState.CheckNameFormat(value, "value");
				this._name = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00006591 File Offset: 0x00004791
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000065B4 File Offset: 0x000047B4
		public string Value
		{
			get
			{
				if (this.Values.Count <= 0)
				{
					return string.Empty;
				}
				return this.Values.AllKeys[0];
			}
			set
			{
				CookieState.CheckValueFormat(value, "value");
				if (this.Values.Count > 0)
				{
					this.Values.AllKeys[0] = value;
					return;
				}
				this.Values.Add(value, string.Empty);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000122 RID: 290 RVA: 0x000065EF File Offset: 0x000047EF
		public NameValueCollection Values
		{
			get
			{
				return this._values;
			}
		}

		// Token: 0x17000027 RID: 39
		public string this[string subName]
		{
			get
			{
				return this.Values[subName];
			}
			set
			{
				this.Values[subName] = value;
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00006614 File Offset: 0x00004814
		public override string ToString()
		{
			return this._name + "=" + ((this._values != null) ? this._values.ToString() : string.Empty);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00006640 File Offset: 0x00004840
		public object Clone()
		{
			return new CookieState(this);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00006648 File Offset: 0x00004848
		private static void CheckNameFormat(string name, string parameterName)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			if (!FormattingUtilities.ValidateHeaderToken(name))
			{
				throw Error.Argument(parameterName, Resources.CookieInvalidName, new object[0]);
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00006672 File Offset: 0x00004872
		private static void CheckValueFormat(string value, string parameterName)
		{
			if (value == null)
			{
				throw Error.ArgumentNull(parameterName);
			}
		}

		// Token: 0x04000057 RID: 87
		private string _name;

		// Token: 0x04000058 RID: 88
		private NameValueCollection _values;
	}
}
