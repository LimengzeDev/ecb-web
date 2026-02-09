using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000057 RID: 87
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public class XmlDsigC14NTransform : Transform
	{
		// Token: 0x0600033E RID: 830 RVA: 0x0000F804 File Offset: 0x0000DA04
		public XmlDsigC14NTransform()
		{
			base.Algorithm = "http://www.w3.org/TR/2001/REC-xml-c14n-20010315";
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000F870 File Offset: 0x0000DA70
		public XmlDsigC14NTransform(bool includeComments)
		{
			this._includeComments = includeComments;
			base.Algorithm = (includeComments ? "http://www.w3.org/TR/2001/REC-xml-c14n-20010315#WithComments" : "http://www.w3.org/TR/2001/REC-xml-c14n-20010315");
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000F8EB File Offset: 0x0000DAEB
		public override Type[] InputTypes
		{
			get
			{
				return this._inputTypes;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0000F8F3 File Offset: 0x0000DAF3
		public override Type[] OutputTypes
		{
			get
			{
				return this._outputTypes;
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000F8FB File Offset: 0x0000DAFB
		public override void LoadInnerXml(XmlNodeList nodeList)
		{
			if (!Utils.GetAllowAdditionalSignatureNodes() && nodeList != null && nodeList.Count > 0)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Xml_UnknownTransform"));
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000F920 File Offset: 0x0000DB20
		protected override XmlNodeList GetInnerXml()
		{
			return null;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000F924 File Offset: 0x0000DB24
		public override void LoadInput(object obj)
		{
			XmlResolver resolver = base.ResolverSet ? this.m_xmlResolver : new XmlSecureResolver(new XmlUrlResolver(), base.BaseURI);
			if (obj is Stream)
			{
				this._cXml = new CanonicalXml((Stream)obj, this._includeComments, resolver, base.BaseURI);
				return;
			}
			if (obj is XmlDocument)
			{
				this._cXml = new CanonicalXml((XmlDocument)obj, resolver, this._includeComments);
				return;
			}
			if (obj is XmlNodeList)
			{
				this._cXml = new CanonicalXml((XmlNodeList)obj, resolver, this._includeComments);
				return;
			}
			throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_IncorrectObjectType"), "obj");
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000F9CF File Offset: 0x0000DBCF
		public override object GetOutput()
		{
			return new MemoryStream(this._cXml.GetBytes());
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000F9E4 File Offset: 0x0000DBE4
		public override object GetOutput(Type type)
		{
			if (type != typeof(Stream) && !type.IsSubclassOf(typeof(Stream)))
			{
				throw new ArgumentException(SecurityResources.GetResourceString("Cryptography_Xml_TransformIncorrectInputType"), "type");
			}
			return new MemoryStream(this._cXml.GetBytes());
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000FA3A File Offset: 0x0000DC3A
		[ComVisible(false)]
		public override byte[] GetDigestedOutput(HashAlgorithm hash)
		{
			return this._cXml.GetDigestedBytes(hash);
		}

		// Token: 0x04000459 RID: 1113
		private Type[] _inputTypes = new Type[]
		{
			typeof(Stream),
			typeof(XmlDocument),
			typeof(XmlNodeList)
		};

		// Token: 0x0400045A RID: 1114
		private Type[] _outputTypes = new Type[]
		{
			typeof(Stream)
		};

		// Token: 0x0400045B RID: 1115
		private CanonicalXml _cXml;

		// Token: 0x0400045C RID: 1116
		private bool _includeComments;
	}
}
