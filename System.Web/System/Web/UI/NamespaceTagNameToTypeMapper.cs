using System;
using System.Collections;
using System.ComponentModel.Design;
using System.IO;
using System.Reflection;
using System.Web.Compilation;
using System.Web.Hosting;
using System.Web.UI.Design;

namespace System.Web.UI
{
	// Token: 0x02000305 RID: 773
	internal class NamespaceTagNameToTypeMapper : ITagNameToTypeMapper
	{
		// Token: 0x060023BE RID: 9150 RVA: 0x0007454F File Offset: 0x0007274F
		internal NamespaceTagNameToTypeMapper(TagNamespaceRegisterEntry nsRegisterEntry, Assembly assembly, TemplateParser parser)
		{
			this._nsRegisterEntry = nsRegisterEntry;
			this._assembly = assembly;
			this._parser = parser;
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x060023BF RID: 9151 RVA: 0x0007456C File Offset: 0x0007276C
		public TagNamespaceRegisterEntry RegisterEntry
		{
			get
			{
				return this._nsRegisterEntry;
			}
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x00074574 File Offset: 0x00072774
		Type ITagNameToTypeMapper.GetControlType(string tagName, IDictionary attribs)
		{
			return this.GetControlType(tagName, attribs, false);
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x00074580 File Offset: 0x00072780
		internal Type GetControlType(string tagName, IDictionary attribs, bool throwOnError)
		{
			string @namespace = this._nsRegisterEntry.Namespace;
			string text;
			if (string.IsNullOrEmpty(@namespace))
			{
				text = tagName;
			}
			else
			{
				text = @namespace + "." + tagName;
			}
			if (this._assembly != null)
			{
				Type result = null;
				if (throwOnError)
				{
					try
					{
						return this._assembly.GetType(text, true, true);
					}
					catch (FileNotFoundException)
					{
						throw;
					}
					catch (FileLoadException)
					{
						throw;
					}
					catch (BadImageFormatException)
					{
						throw;
					}
					catch
					{
						return result;
					}
				}
				result = this._assembly.GetType(text, false, true);
				return result;
			}
			if (this._parser.FInDesigner && this._parser.DesignerHost != null)
			{
				if (this._parser.DesignerHost.RootComponent != null)
				{
					WebFormsRootDesigner webFormsRootDesigner = this._parser.DesignerHost.GetDesigner(this._parser.DesignerHost.RootComponent) as WebFormsRootDesigner;
					if (webFormsRootDesigner != null)
					{
						WebFormsReferenceManager referenceManager = webFormsRootDesigner.ReferenceManager;
						if (referenceManager != null)
						{
							Type type = referenceManager.GetType(this._nsRegisterEntry.TagPrefix, tagName);
							if (type != null)
							{
								return type;
							}
						}
					}
				}
				ITypeResolutionService typeResolutionService = (ITypeResolutionService)this._parser.DesignerHost.GetService(typeof(ITypeResolutionService));
				if (typeResolutionService != null)
				{
					Type type2 = typeResolutionService.GetType(text, false, true);
					if (type2 != null)
					{
						return type2;
					}
				}
			}
			if (!HostingEnvironment.IsHosted)
			{
				return null;
			}
			return BuildManager.GetTypeFromCodeAssembly(text, true);
		}

		// Token: 0x04001CC7 RID: 7367
		private TagNamespaceRegisterEntry _nsRegisterEntry;

		// Token: 0x04001CC8 RID: 7368
		private Assembly _assembly;

		// Token: 0x04001CC9 RID: 7369
		private TemplateParser _parser;
	}
}
