using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace System.Web.Compilation
{
	// Token: 0x02000855 RID: 2133
	internal class PreservationFileWriter
	{
		// Token: 0x06006523 RID: 25891 RVA: 0x001638B0 File Offset: 0x00161AB0
		internal PreservationFileWriter(bool precompilationMode)
		{
			this._precompilationMode = precompilationMode;
		}

		// Token: 0x06006524 RID: 25892 RVA: 0x001638C0 File Offset: 0x00161AC0
		internal void SaveBuildResultToFile(string preservationFile, BuildResult result, long hashCode)
		{
			this._writer = new XmlTextWriter(preservationFile, Encoding.UTF8);
			try
			{
				this._writer.Formatting = Formatting.Indented;
				this._writer.Indentation = 4;
				this._writer.WriteStartDocument();
				this._writer.WriteStartElement("preserve");
				this.SetAttribute("resultType", ((int)result.GetCode()).ToString(CultureInfo.InvariantCulture));
				if (result.VirtualPath != null)
				{
					this.SetAttribute("virtualPath", result.VirtualPath.VirtualPathString);
				}
				this.SetAttribute("hash", result.ComputeHashCode(hashCode).ToString("x", CultureInfo.InvariantCulture));
				string virtualPathDependenciesHash = result.VirtualPathDependenciesHash;
				if (virtualPathDependenciesHash != null)
				{
					this.SetAttribute("filehash", virtualPathDependenciesHash);
				}
				result.SetPreservedAttributes(this);
				this.SaveDependencies(result.VirtualPathDependencies);
				this._writer.WriteEndElement();
				this._writer.WriteEndDocument();
				this._writer.Close();
			}
			catch
			{
				this._writer.Close();
				File.Delete(preservationFile);
				throw;
			}
		}

		// Token: 0x06006525 RID: 25893 RVA: 0x001639E8 File Offset: 0x00161BE8
		private void SaveDependencies(ICollection dependencies)
		{
			if (dependencies != null)
			{
				this._writer.WriteStartElement("filedeps");
				foreach (object obj in dependencies)
				{
					string value = (string)obj;
					this._writer.WriteStartElement("filedep");
					this._writer.WriteAttributeString("name", value);
					this._writer.WriteEndElement();
				}
				this._writer.WriteEndElement();
			}
		}

		// Token: 0x06006526 RID: 25894 RVA: 0x00163A80 File Offset: 0x00161C80
		internal void SetAttribute(string name, string value)
		{
			this._writer.WriteAttributeString(name, value);
		}

		// Token: 0x04003427 RID: 13351
		private XmlTextWriter _writer;

		// Token: 0x04003428 RID: 13352
		private bool _precompilationMode;

		// Token: 0x04003429 RID: 13353
		internal const string fileDependenciesTagName = "filedeps";

		// Token: 0x0400342A RID: 13354
		internal const string fileDependencyTagName = "filedep";

		// Token: 0x0400342B RID: 13355
		internal const string buildResultDependenciesTagName = "builddeps";

		// Token: 0x0400342C RID: 13356
		internal const string buildResultDependencyTagName = "builddep";
	}
}
