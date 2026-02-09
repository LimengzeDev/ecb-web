using System;
using System.Web;
using System.Web.UI;

namespace CKFinder.Settings
{
	// Token: 0x0200002C RID: 44
	public class ResourceType
	{
		// Token: 0x060000CB RID: 203 RVA: 0x00007CFC File Offset: 0x00006CFC
		internal ResourceType(string name)
		{
			this.Name = name;
			this.Url = "";
			this.Dir = "";
			this.MaxSize = 0;
			this.AllowedExtensions = new string[0];
			this.DeniedExtensions = new string[0];
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00007D50 File Offset: 0x00006D50
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00007D68 File Offset: 0x00006D68
		public string Url
		{
			get
			{
				return this._Url;
			}
			set
			{
				this._Url = value;
				if (this._Url.StartsWith("~"))
				{
					this._Url = ((Page)HttpContext.Current.Handler).ResolveUrl(this._Url);
				}
				if (!this._Url.EndsWith("/"))
				{
					this._Url += "/";
				}
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00007DE0 File Offset: 0x00006DE0
		public bool CheckExtension(string extension)
		{
			bool result;
			if (extension.Length == 0)
			{
				result = true;
			}
			else
			{
				extension = extension.TrimStart(new char[]
				{
					'.'
				}).ToLower();
				if (this.DeniedExtensions.Length > 0)
				{
					if (Array.IndexOf<string>(this.DeniedExtensions, extension) >= 0)
					{
						return false;
					}
				}
				result = (this.AllowedExtensions.Length <= 0 || Array.IndexOf<string>(this.AllowedExtensions, extension) >= 0);
			}
			return result;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00007E74 File Offset: 0x00006E74
		public string GetTargetDirectory()
		{
			string result;
			if (this.Dir.Length == 0)
			{
				result = HttpContext.Current.Server.MapPath(this.Url);
			}
			else
			{
				result = this.Dir;
			}
			return result;
		}

		// Token: 0x04000087 RID: 135
		internal string Name;

		// Token: 0x04000088 RID: 136
		private string _Url;

		// Token: 0x04000089 RID: 137
		public string Dir;

		// Token: 0x0400008A RID: 138
		public int MaxSize;

		// Token: 0x0400008B RID: 139
		public string[] AllowedExtensions;

		// Token: 0x0400008C RID: 140
		public string[] DeniedExtensions;
	}
}
