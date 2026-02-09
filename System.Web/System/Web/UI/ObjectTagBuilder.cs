using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002CC RID: 716
	public sealed class ObjectTagBuilder : ControlBuilder
	{
		// Token: 0x06002051 RID: 8273 RVA: 0x00067BBC File Offset: 0x00065DBC
		public override void Init(TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string id, IDictionary attribs)
		{
			if (id == null)
			{
				throw new HttpException(SR.GetString("Object_tag_must_have_id"));
			}
			base.ID = id;
			string text = (string)attribs["scope"];
			if (text == null)
			{
				this._scope = ObjectTagScope.Default;
			}
			else if (StringUtil.EqualsIgnoreCase(text, "page"))
			{
				this._scope = ObjectTagScope.Page;
			}
			else if (StringUtil.EqualsIgnoreCase(text, "session"))
			{
				this._scope = ObjectTagScope.Session;
			}
			else if (StringUtil.EqualsIgnoreCase(text, "application"))
			{
				this._scope = ObjectTagScope.Application;
			}
			else
			{
				if (!StringUtil.EqualsIgnoreCase(text, "appinstance"))
				{
					throw new HttpException(SR.GetString("Invalid_scope", new object[]
					{
						text
					}));
				}
				this._scope = ObjectTagScope.AppInstance;
			}
			Util.GetAndRemoveBooleanAttribute(attribs, "latebinding", ref this._fLateBinding);
			string text2 = (string)attribs["class"];
			if (text2 != null)
			{
				this._type = parser.GetType(text2);
			}
			if (this._type == null)
			{
				text2 = (string)attribs["classid"];
				if (text2 != null)
				{
					Guid clsid = new Guid(text2);
					this._type = Type.GetTypeFromCLSID(clsid);
					if (this._type == null)
					{
						throw new HttpException(SR.GetString("Invalid_clsid", new object[]
						{
							text2
						}));
					}
					if (this._fLateBinding || Util.IsLateBoundComClassicType(this._type))
					{
						this._lateBound = true;
						this._clsid = text2;
					}
					else
					{
						parser.AddTypeDependency(this._type);
					}
				}
			}
			if (this._type == null)
			{
				text2 = (string)attribs["progid"];
				if (text2 != null)
				{
					this._type = Type.GetTypeFromProgID(text2);
					if (this._type == null)
					{
						throw new HttpException(SR.GetString("Invalid_progid", new object[]
						{
							text2
						}));
					}
					if (this._fLateBinding || Util.IsLateBoundComClassicType(this._type))
					{
						this._lateBound = true;
						this._progid = text2;
					}
					else
					{
						parser.AddTypeDependency(this._type);
					}
				}
			}
			if (this._type == null)
			{
				throw new HttpException(SR.GetString("Object_tag_must_have_class_classid_or_progid"));
			}
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x00003A85 File Offset: 0x00001C85
		public override void AppendLiteralString(string s)
		{
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06002054 RID: 8276 RVA: 0x00067DE3 File Offset: 0x00065FE3
		internal ObjectTagScope Scope
		{
			get
			{
				return this._scope;
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06002055 RID: 8277 RVA: 0x00067DEB File Offset: 0x00065FEB
		internal Type ObjectType
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06002056 RID: 8278 RVA: 0x00067DF3 File Offset: 0x00065FF3
		internal bool LateBound
		{
			get
			{
				return this._lateBound;
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06002057 RID: 8279 RVA: 0x00067DFB File Offset: 0x00065FFB
		internal Type DeclaredType
		{
			get
			{
				if (!this._lateBound)
				{
					return this.ObjectType;
				}
				return typeof(object);
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06002058 RID: 8280 RVA: 0x00067E16 File Offset: 0x00066016
		internal string Progid
		{
			get
			{
				return this._progid;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06002059 RID: 8281 RVA: 0x00067E1E File Offset: 0x0006601E
		internal string Clsid
		{
			get
			{
				return this._clsid;
			}
		}

		// Token: 0x04001B0A RID: 6922
		private ObjectTagScope _scope;

		// Token: 0x04001B0B RID: 6923
		private Type _type;

		// Token: 0x04001B0C RID: 6924
		private bool _lateBound;

		// Token: 0x04001B0D RID: 6925
		private string _progid;

		// Token: 0x04001B0E RID: 6926
		private string _clsid;

		// Token: 0x04001B0F RID: 6927
		private bool _fLateBinding;
	}
}
