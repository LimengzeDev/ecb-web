using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000240 RID: 576
	public abstract class BaseTemplateParser : TemplateParser
	{
		// Token: 0x06001ADC RID: 6876 RVA: 0x000542C4 File Offset: 0x000524C4
		internal Type GetDesignTimeUserControlType(string tagPrefix, string tagName)
		{
			Type result = typeof(UserControl);
			IDesignerHost designerHost = base.DesignerHost;
			if (designerHost != null)
			{
				IUserControlTypeResolutionService userControlTypeResolutionService = (IUserControlTypeResolutionService)designerHost.GetService(typeof(IUserControlTypeResolutionService));
				if (userControlTypeResolutionService != null)
				{
					try
					{
						result = userControlTypeResolutionService.GetType(tagPrefix, tagName);
					}
					catch
					{
					}
				}
			}
			return result;
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x00054320 File Offset: 0x00052520
		protected internal Type GetUserControlType(string virtualPath)
		{
			return this.GetUserControlType(VirtualPath.Create(virtualPath));
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x00054330 File Offset: 0x00052530
		internal Type GetUserControlType(VirtualPath virtualPath)
		{
			Type type = this.GetReferencedType(virtualPath, false);
			if (type == null)
			{
				if (this._pageParserFilter != null)
				{
					type = this._pageParserFilter.GetNoCompileUserControlType();
				}
				if (type == null)
				{
					base.ProcessError(SR.GetString("Cant_use_nocompile_uc", new object[]
					{
						virtualPath
					}));
				}
			}
			else
			{
				Util.CheckAssignableType(typeof(UserControl), type);
			}
			return type;
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x00054399 File Offset: 0x00052599
		protected Type GetReferencedType(string virtualPath)
		{
			return this.GetReferencedType(VirtualPath.Create(virtualPath));
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x000543A7 File Offset: 0x000525A7
		internal Type GetReferencedType(VirtualPath virtualPath)
		{
			return this.GetReferencedType(virtualPath, true);
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x000543B4 File Offset: 0x000525B4
		internal Type GetReferencedType(VirtualPath virtualPath, bool allowNoCompile)
		{
			virtualPath = base.ResolveVirtualPath(virtualPath);
			if (this._pageParserFilter != null && !this._pageParserFilter.AllowVirtualReference(base.CompConfig, virtualPath))
			{
				base.ProcessError(SR.GetString("Reference_not_allowed", new object[]
				{
					virtualPath
				}));
			}
			BuildResult buildResult = null;
			try
			{
				buildResult = BuildManager.GetVPathBuildResult(virtualPath);
			}
			catch (HttpCompileException ex)
			{
				if (ex.VirtualPathDependencies != null)
				{
					foreach (object obj in ex.VirtualPathDependencies)
					{
						string virtualPath2 = (string)obj;
						base.AddSourceDependency(VirtualPath.Create(virtualPath2));
					}
				}
				throw;
			}
			catch
			{
				if (this.IgnoreParseErrors)
				{
					base.AddSourceDependency(virtualPath);
				}
				throw;
			}
			BuildResultNoCompileTemplateControl buildResultNoCompileTemplateControl = buildResult as BuildResultNoCompileTemplateControl;
			Type type;
			if (buildResultNoCompileTemplateControl != null)
			{
				if (!allowNoCompile)
				{
					return null;
				}
				type = buildResultNoCompileTemplateControl.BaseType;
			}
			else
			{
				if (!(buildResult is BuildResultCompiledType))
				{
					throw new HttpException(SR.GetString("Invalid_typeless_reference", new object[]
					{
						"src"
					}));
				}
				BuildResultCompiledType buildResultCompiledType = (BuildResultCompiledType)buildResult;
				type = buildResultCompiledType.ResultType;
			}
			base.AddTypeDependency(type);
			base.AddBuildResultDependency(buildResult);
			return type;
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x000544FC File Offset: 0x000526FC
		internal override void ProcessDirective(string directiveName, IDictionary directive)
		{
			if (StringUtil.EqualsIgnoreCase(directiveName, "register"))
			{
				string andRemoveNonEmptyIdentifierAttribute = Util.GetAndRemoveNonEmptyIdentifierAttribute(directive, "tagprefix", true);
				string andRemoveNonEmptyIdentifierAttribute2 = Util.GetAndRemoveNonEmptyIdentifierAttribute(directive, "tagname", false);
				VirtualPath andRemoveVirtualPathAttribute = Util.GetAndRemoveVirtualPathAttribute(directive, "src", false);
				string andRemoveNonEmptyNoSpaceAttribute = Util.GetAndRemoveNonEmptyNoSpaceAttribute(directive, "namespace", false);
				string andRemoveNonEmptyAttribute = Util.GetAndRemoveNonEmptyAttribute(directive, "assembly", false);
				RegisterDirectiveEntry registerDirectiveEntry;
				if (andRemoveNonEmptyIdentifierAttribute2 != null)
				{
					if (andRemoveVirtualPathAttribute == null)
					{
						throw new HttpException(SR.GetString("Missing_attr", new object[]
						{
							"src"
						}));
					}
					if (andRemoveNonEmptyNoSpaceAttribute != null)
					{
						throw new HttpException(SR.GetString("Invalid_attr", new object[]
						{
							"namespace",
							"tagname"
						}));
					}
					if (andRemoveNonEmptyAttribute != null)
					{
						throw new HttpException(SR.GetString("Invalid_attr", new object[]
						{
							"assembly",
							"tagname"
						}));
					}
					UserControlRegisterEntry userControlRegisterEntry = new UserControlRegisterEntry(andRemoveNonEmptyIdentifierAttribute, andRemoveNonEmptyIdentifierAttribute2);
					userControlRegisterEntry.UserControlSource = andRemoveVirtualPathAttribute;
					registerDirectiveEntry = userControlRegisterEntry;
					base.TypeMapper.ProcessUserControlRegistration(userControlRegisterEntry);
				}
				else
				{
					if (andRemoveVirtualPathAttribute != null)
					{
						throw new HttpException(SR.GetString("Missing_attr", new object[]
						{
							"tagname"
						}));
					}
					if (andRemoveNonEmptyNoSpaceAttribute == null)
					{
						throw new HttpException(SR.GetString("Missing_attr", new object[]
						{
							"namespace"
						}));
					}
					TagNamespaceRegisterEntry tagNamespaceRegisterEntry = new TagNamespaceRegisterEntry(andRemoveNonEmptyIdentifierAttribute, andRemoveNonEmptyNoSpaceAttribute, andRemoveNonEmptyAttribute);
					registerDirectiveEntry = tagNamespaceRegisterEntry;
					base.TypeMapper.ProcessTagNamespaceRegistration(tagNamespaceRegisterEntry);
				}
				registerDirectiveEntry.Line = this._lineNumber;
				registerDirectiveEntry.VirtualPath = base.CurrentVirtualPathString;
				Util.CheckUnknownDirectiveAttributes(directiveName, directive);
				return;
			}
			base.ProcessDirective(directiveName, directive);
		}

		// Token: 0x0400186F RID: 6255
		private const string _sourceString = "src";

		// Token: 0x04001870 RID: 6256
		private const string _namespaceString = "namespace";

		// Token: 0x04001871 RID: 6257
		private const string _tagnameString = "tagname";
	}
}
