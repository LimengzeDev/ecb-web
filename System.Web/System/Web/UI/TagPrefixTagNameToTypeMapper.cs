using System;
using System.Collections;
using System.IO;

namespace System.Web.UI
{
	// Token: 0x02000306 RID: 774
	internal class TagPrefixTagNameToTypeMapper : ITagNameToTypeMapper
	{
		// Token: 0x060023C2 RID: 9154 RVA: 0x00074700 File Offset: 0x00072900
		internal TagPrefixTagNameToTypeMapper(string tagPrefix)
		{
			this._tagPrefix = tagPrefix;
			this._mappers = new ArrayList();
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x0007471A File Offset: 0x0007291A
		internal void AddNamespaceMapper(NamespaceTagNameToTypeMapper mapper)
		{
			this._mappers.Add(mapper);
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x0007472C File Offset: 0x0007292C
		Type ITagNameToTypeMapper.GetControlType(string tagName, IDictionary attribs)
		{
			Type type = null;
			Exception ex = null;
			foreach (object obj in this._mappers)
			{
				NamespaceTagNameToTypeMapper namespaceTagNameToTypeMapper = (NamespaceTagNameToTypeMapper)obj;
				Type controlType = ((ITagNameToTypeMapper)namespaceTagNameToTypeMapper).GetControlType(tagName, attribs);
				if (controlType != null)
				{
					if (type == null)
					{
						type = controlType;
					}
					else if (type != controlType)
					{
						throw new HttpParseException(SR.GetString("Ambiguous_server_tag", new object[]
						{
							this._tagPrefix + ":" + tagName
						}), null, namespaceTagNameToTypeMapper.RegisterEntry.VirtualPath, null, namespaceTagNameToTypeMapper.RegisterEntry.Line);
					}
				}
			}
			if (type == null)
			{
				try
				{
					foreach (object obj2 in this._mappers)
					{
						NamespaceTagNameToTypeMapper namespaceTagNameToTypeMapper2 = (NamespaceTagNameToTypeMapper)obj2;
						namespaceTagNameToTypeMapper2.GetControlType(tagName, attribs, true);
					}
				}
				catch (FileNotFoundException ex2)
				{
					ex = ex2;
				}
				catch (FileLoadException ex3)
				{
					ex = ex3;
				}
				catch (BadImageFormatException ex4)
				{
					ex = ex4;
				}
			}
			if (ex != null)
			{
				throw new HttpException(SR.GetString("ControlAdapters_TypeNotFound", new object[]
				{
					this._tagPrefix + ":" + tagName
				}) + " " + ex.Message, ex);
			}
			if (type == null)
			{
				throw new HttpException(SR.GetString("Unknown_server_tag", new object[]
				{
					this._tagPrefix + ":" + tagName
				}));
			}
			return type;
		}

		// Token: 0x04001CCA RID: 7370
		private string _tagPrefix;

		// Token: 0x04001CCB RID: 7371
		private ArrayList _mappers;
	}
}
