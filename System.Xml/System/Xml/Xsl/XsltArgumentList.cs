using System;
using System.Collections;

namespace System.Xml.Xsl
{
	// Token: 0x020002D8 RID: 728
	public class XsltArgumentList
	{
		// Token: 0x06002BB6 RID: 11190 RVA: 0x000E8313 File Offset: 0x000E6513
		public object GetParam(string name, string namespaceUri)
		{
			return this.parameters[new XmlQualifiedName(name, namespaceUri)];
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x000E8327 File Offset: 0x000E6527
		public object GetExtensionObject(string namespaceUri)
		{
			return this.extensions[namespaceUri];
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x000E8338 File Offset: 0x000E6538
		public void AddParam(string name, string namespaceUri, object parameter)
		{
			XsltArgumentList.CheckArgumentNull(name, "name");
			XsltArgumentList.CheckArgumentNull(namespaceUri, "namespaceUri");
			XsltArgumentList.CheckArgumentNull(parameter, "parameter");
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name, namespaceUri);
			xmlQualifiedName.Verify();
			this.parameters.Add(xmlQualifiedName, parameter);
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x000E8381 File Offset: 0x000E6581
		public void AddExtensionObject(string namespaceUri, object extension)
		{
			XsltArgumentList.CheckArgumentNull(namespaceUri, "namespaceUri");
			XsltArgumentList.CheckArgumentNull(extension, "extension");
			this.extensions.Add(namespaceUri, extension);
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x000E83A8 File Offset: 0x000E65A8
		public object RemoveParam(string name, string namespaceUri)
		{
			XmlQualifiedName key = new XmlQualifiedName(name, namespaceUri);
			object result = this.parameters[key];
			this.parameters.Remove(key);
			return result;
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x000E83D8 File Offset: 0x000E65D8
		public object RemoveExtensionObject(string namespaceUri)
		{
			object result = this.extensions[namespaceUri];
			this.extensions.Remove(namespaceUri);
			return result;
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06002BBC RID: 11196 RVA: 0x000E83FF File Offset: 0x000E65FF
		// (remove) Token: 0x06002BBD RID: 11197 RVA: 0x000E8418 File Offset: 0x000E6618
		public event XsltMessageEncounteredEventHandler XsltMessageEncountered
		{
			add
			{
				this.xsltMessageEncountered = (XsltMessageEncounteredEventHandler)Delegate.Combine(this.xsltMessageEncountered, value);
			}
			remove
			{
				this.xsltMessageEncountered = (XsltMessageEncounteredEventHandler)Delegate.Remove(this.xsltMessageEncountered, value);
			}
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x000E8431 File Offset: 0x000E6631
		public void Clear()
		{
			this.parameters.Clear();
			this.extensions.Clear();
			this.xsltMessageEncountered = null;
		}

		// Token: 0x06002BBF RID: 11199 RVA: 0x000E8450 File Offset: 0x000E6650
		private static void CheckArgumentNull(object param, string paramName)
		{
			if (param == null)
			{
				throw new ArgumentNullException(paramName);
			}
		}

		// Token: 0x0400132C RID: 4908
		private Hashtable parameters = new Hashtable();

		// Token: 0x0400132D RID: 4909
		private Hashtable extensions = new Hashtable();

		// Token: 0x0400132E RID: 4910
		internal XsltMessageEncounteredEventHandler xsltMessageEncountered;
	}
}
