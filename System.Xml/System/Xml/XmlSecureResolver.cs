using System;
using System.IO;
using System.Net;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000098 RID: 152
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class XmlSecureResolver : XmlResolver
	{
		// Token: 0x06000559 RID: 1369 RVA: 0x00013FF8 File Offset: 0x000121F8
		public XmlSecureResolver(XmlResolver resolver, string securityUrl) : this(resolver, XmlSecureResolver.CreateEvidenceForUrl(securityUrl))
		{
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00014007 File Offset: 0x00012207
		public XmlSecureResolver(XmlResolver resolver, Evidence evidence) : this(resolver, SecurityManager.GetStandardSandbox(evidence))
		{
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00014016 File Offset: 0x00012216
		public XmlSecureResolver(XmlResolver resolver, PermissionSet permissionSet)
		{
			this.resolver = resolver;
			this.permissionSet = permissionSet;
		}

		// Token: 0x17000109 RID: 265
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x0001402C File Offset: 0x0001222C
		public override ICredentials Credentials
		{
			set
			{
				this.resolver.Credentials = value;
			}
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001403A File Offset: 0x0001223A
		public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			this.permissionSet.PermitOnly();
			return this.resolver.GetEntity(absoluteUri, role, ofObjectToReturn);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00014055 File Offset: 0x00012255
		public override Uri ResolveUri(Uri baseUri, string relativeUri)
		{
			return this.resolver.ResolveUri(baseUri, relativeUri);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00014064 File Offset: 0x00012264
		public static Evidence CreateEvidenceForUrl(string securityUrl)
		{
			Evidence evidence = new Evidence();
			if (securityUrl != null && securityUrl.Length > 0)
			{
				evidence.AddHostEvidence<Url>(new Url(securityUrl));
				evidence.AddHostEvidence<Zone>(Zone.CreateFromUrl(securityUrl));
				Uri uri = new Uri(securityUrl, UriKind.RelativeOrAbsolute);
				if (uri.IsAbsoluteUri && !uri.IsFile)
				{
					evidence.AddHostEvidence<Site>(Site.CreateFromUrl(securityUrl));
				}
				if (uri.IsAbsoluteUri && uri.IsUnc)
				{
					string directoryName = Path.GetDirectoryName(uri.LocalPath);
					if (directoryName != null && directoryName.Length != 0)
					{
						evidence.AddHostEvidence<XmlSecureResolver.UncDirectory>(new XmlSecureResolver.UncDirectory(directoryName));
					}
				}
			}
			return evidence;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x000140F3 File Offset: 0x000122F3
		public override Task<object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			this.permissionSet.PermitOnly();
			return this.resolver.GetEntityAsync(absoluteUri, role, ofObjectToReturn);
		}

		// Token: 0x04000245 RID: 581
		private XmlResolver resolver;

		// Token: 0x04000246 RID: 582
		private PermissionSet permissionSet;

		// Token: 0x02000316 RID: 790
		[Serializable]
		private class UncDirectory : EvidenceBase, IIdentityPermissionFactory
		{
			// Token: 0x06002DC0 RID: 11712 RVA: 0x000EE155 File Offset: 0x000EC355
			public UncDirectory(string uncDirectory)
			{
				this.uncDir = uncDirectory;
			}

			// Token: 0x06002DC1 RID: 11713 RVA: 0x000EE164 File Offset: 0x000EC364
			public IPermission CreateIdentityPermission(Evidence evidence)
			{
				return new FileIOPermission(FileIOPermissionAccess.Read, this.uncDir);
			}

			// Token: 0x06002DC2 RID: 11714 RVA: 0x000EE172 File Offset: 0x000EC372
			public override EvidenceBase Clone()
			{
				return new XmlSecureResolver.UncDirectory(this.uncDir);
			}

			// Token: 0x06002DC3 RID: 11715 RVA: 0x000EE180 File Offset: 0x000EC380
			private SecurityElement ToXml()
			{
				SecurityElement securityElement = new SecurityElement("System.Xml.XmlSecureResolver");
				securityElement.AddAttribute("version", "1");
				securityElement.AddChild(new SecurityElement("UncDirectory", this.uncDir));
				return securityElement;
			}

			// Token: 0x06002DC4 RID: 11716 RVA: 0x000EE1BF File Offset: 0x000EC3BF
			public override string ToString()
			{
				return this.ToXml().ToString();
			}

			// Token: 0x0400148E RID: 5262
			private string uncDir;
		}
	}
}
