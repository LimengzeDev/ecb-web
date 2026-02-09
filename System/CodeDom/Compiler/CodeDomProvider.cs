using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.CodeDom.Compiler
{
	// Token: 0x0200066E RID: 1646
	[ToolboxItem(false)]
	[ComVisible(true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class CodeDomProvider : Component
	{
		// Token: 0x06003B9F RID: 15263 RVA: 0x000F61BC File Offset: 0x000F43BC
		[ComVisible(false)]
		public static CodeDomProvider CreateProvider(string language, IDictionary<string, string> providerOptions)
		{
			CompilerInfo compilerInfo = CodeDomProvider.GetCompilerInfo(language);
			return compilerInfo.CreateProvider(providerOptions);
		}

		// Token: 0x06003BA0 RID: 15264 RVA: 0x000F61D8 File Offset: 0x000F43D8
		[ComVisible(false)]
		public static CodeDomProvider CreateProvider(string language)
		{
			CompilerInfo compilerInfo = CodeDomProvider.GetCompilerInfo(language);
			return compilerInfo.CreateProvider();
		}

		// Token: 0x06003BA1 RID: 15265 RVA: 0x000F61F4 File Offset: 0x000F43F4
		[ComVisible(false)]
		public static string GetLanguageFromExtension(string extension)
		{
			CompilerInfo compilerInfoForExtensionNoThrow = CodeDomProvider.GetCompilerInfoForExtensionNoThrow(extension);
			if (compilerInfoForExtensionNoThrow == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("CodeDomProvider_NotDefined"));
			}
			return compilerInfoForExtensionNoThrow._compilerLanguages[0];
		}

		// Token: 0x06003BA2 RID: 15266 RVA: 0x000F6223 File Offset: 0x000F4423
		[ComVisible(false)]
		public static bool IsDefinedLanguage(string language)
		{
			return CodeDomProvider.GetCompilerInfoForLanguageNoThrow(language) != null;
		}

		// Token: 0x06003BA3 RID: 15267 RVA: 0x000F622E File Offset: 0x000F442E
		[ComVisible(false)]
		public static bool IsDefinedExtension(string extension)
		{
			return CodeDomProvider.GetCompilerInfoForExtensionNoThrow(extension) != null;
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x000F623C File Offset: 0x000F443C
		[ComVisible(false)]
		public static CompilerInfo GetCompilerInfo(string language)
		{
			CompilerInfo compilerInfoForLanguageNoThrow = CodeDomProvider.GetCompilerInfoForLanguageNoThrow(language);
			if (compilerInfoForLanguageNoThrow == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("CodeDomProvider_NotDefined"));
			}
			return compilerInfoForLanguageNoThrow;
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x000F6264 File Offset: 0x000F4464
		private static CompilerInfo GetCompilerInfoForLanguageNoThrow(string language)
		{
			if (language == null)
			{
				throw new ArgumentNullException("language");
			}
			return (CompilerInfo)CodeDomProvider.Config._compilerLanguages[language.Trim()];
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x000F629C File Offset: 0x000F449C
		private static CompilerInfo GetCompilerInfoForExtensionNoThrow(string extension)
		{
			if (extension == null)
			{
				throw new ArgumentNullException("extension");
			}
			return (CompilerInfo)CodeDomProvider.Config._compilerExtensions[extension.Trim()];
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x000F62D4 File Offset: 0x000F44D4
		[ComVisible(false)]
		public static CompilerInfo[] GetAllCompilerInfo()
		{
			ArrayList allCompilerInfo = CodeDomProvider.Config._allCompilerInfo;
			return (CompilerInfo[])allCompilerInfo.ToArray(typeof(CompilerInfo));
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06003BA8 RID: 15272 RVA: 0x000F6304 File Offset: 0x000F4504
		private static CodeDomCompilationConfiguration Config
		{
			get
			{
				CodeDomCompilationConfiguration codeDomCompilationConfiguration = (CodeDomCompilationConfiguration)PrivilegedConfigurationManager.GetSection("system.codedom");
				if (codeDomCompilationConfiguration == null)
				{
					return CodeDomCompilationConfiguration.Default;
				}
				return codeDomCompilationConfiguration;
			}
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06003BA9 RID: 15273 RVA: 0x000F632B File Offset: 0x000F452B
		public virtual string FileExtension
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06003BAA RID: 15274 RVA: 0x000F6332 File Offset: 0x000F4532
		public virtual LanguageOptions LanguageOptions
		{
			get
			{
				return LanguageOptions.None;
			}
		}

		// Token: 0x06003BAB RID: 15275
		[Obsolete("Callers should not use the ICodeGenerator interface and should instead use the methods directly on the CodeDomProvider class. Those inheriting from CodeDomProvider must still implement this interface, and should exclude this warning or also obsolete this method.")]
		public abstract ICodeGenerator CreateGenerator();

		// Token: 0x06003BAC RID: 15276 RVA: 0x000F6335 File Offset: 0x000F4535
		public virtual ICodeGenerator CreateGenerator(TextWriter output)
		{
			return this.CreateGenerator();
		}

		// Token: 0x06003BAD RID: 15277 RVA: 0x000F633D File Offset: 0x000F453D
		public virtual ICodeGenerator CreateGenerator(string fileName)
		{
			return this.CreateGenerator();
		}

		// Token: 0x06003BAE RID: 15278
		[Obsolete("Callers should not use the ICodeCompiler interface and should instead use the methods directly on the CodeDomProvider class. Those inheriting from CodeDomProvider must still implement this interface, and should exclude this warning or also obsolete this method.")]
		public abstract ICodeCompiler CreateCompiler();

		// Token: 0x06003BAF RID: 15279 RVA: 0x000F6345 File Offset: 0x000F4545
		[Obsolete("Callers should not use the ICodeParser interface and should instead use the methods directly on the CodeDomProvider class. Those inheriting from CodeDomProvider must still implement this interface, and should exclude this warning or also obsolete this method.")]
		public virtual ICodeParser CreateParser()
		{
			return null;
		}

		// Token: 0x06003BB0 RID: 15280 RVA: 0x000F6348 File Offset: 0x000F4548
		public virtual TypeConverter GetConverter(Type type)
		{
			return TypeDescriptor.GetConverter(type);
		}

		// Token: 0x06003BB1 RID: 15281 RVA: 0x000F6350 File Offset: 0x000F4550
		public virtual CompilerResults CompileAssemblyFromDom(CompilerParameters options, params CodeCompileUnit[] compilationUnits)
		{
			return this.CreateCompilerHelper().CompileAssemblyFromDomBatch(options, compilationUnits);
		}

		// Token: 0x06003BB2 RID: 15282 RVA: 0x000F635F File Offset: 0x000F455F
		public virtual CompilerResults CompileAssemblyFromFile(CompilerParameters options, params string[] fileNames)
		{
			return this.CreateCompilerHelper().CompileAssemblyFromFileBatch(options, fileNames);
		}

		// Token: 0x06003BB3 RID: 15283 RVA: 0x000F636E File Offset: 0x000F456E
		public virtual CompilerResults CompileAssemblyFromSource(CompilerParameters options, params string[] sources)
		{
			return this.CreateCompilerHelper().CompileAssemblyFromSourceBatch(options, sources);
		}

		// Token: 0x06003BB4 RID: 15284 RVA: 0x000F637D File Offset: 0x000F457D
		public virtual bool IsValidIdentifier(string value)
		{
			return this.CreateGeneratorHelper().IsValidIdentifier(value);
		}

		// Token: 0x06003BB5 RID: 15285 RVA: 0x000F638B File Offset: 0x000F458B
		public virtual string CreateEscapedIdentifier(string value)
		{
			return this.CreateGeneratorHelper().CreateEscapedIdentifier(value);
		}

		// Token: 0x06003BB6 RID: 15286 RVA: 0x000F6399 File Offset: 0x000F4599
		public virtual string CreateValidIdentifier(string value)
		{
			return this.CreateGeneratorHelper().CreateValidIdentifier(value);
		}

		// Token: 0x06003BB7 RID: 15287 RVA: 0x000F63A7 File Offset: 0x000F45A7
		public virtual string GetTypeOutput(CodeTypeReference type)
		{
			return this.CreateGeneratorHelper().GetTypeOutput(type);
		}

		// Token: 0x06003BB8 RID: 15288 RVA: 0x000F63B5 File Offset: 0x000F45B5
		public virtual bool Supports(GeneratorSupport generatorSupport)
		{
			return this.CreateGeneratorHelper().Supports(generatorSupport);
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x000F63C3 File Offset: 0x000F45C3
		public virtual void GenerateCodeFromExpression(CodeExpression expression, TextWriter writer, CodeGeneratorOptions options)
		{
			this.CreateGeneratorHelper().GenerateCodeFromExpression(expression, writer, options);
		}

		// Token: 0x06003BBA RID: 15290 RVA: 0x000F63D3 File Offset: 0x000F45D3
		public virtual void GenerateCodeFromStatement(CodeStatement statement, TextWriter writer, CodeGeneratorOptions options)
		{
			this.CreateGeneratorHelper().GenerateCodeFromStatement(statement, writer, options);
		}

		// Token: 0x06003BBB RID: 15291 RVA: 0x000F63E3 File Offset: 0x000F45E3
		public virtual void GenerateCodeFromNamespace(CodeNamespace codeNamespace, TextWriter writer, CodeGeneratorOptions options)
		{
			this.CreateGeneratorHelper().GenerateCodeFromNamespace(codeNamespace, writer, options);
		}

		// Token: 0x06003BBC RID: 15292 RVA: 0x000F63F3 File Offset: 0x000F45F3
		public virtual void GenerateCodeFromCompileUnit(CodeCompileUnit compileUnit, TextWriter writer, CodeGeneratorOptions options)
		{
			this.CreateGeneratorHelper().GenerateCodeFromCompileUnit(compileUnit, writer, options);
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x000F6403 File Offset: 0x000F4603
		public virtual void GenerateCodeFromType(CodeTypeDeclaration codeType, TextWriter writer, CodeGeneratorOptions options)
		{
			this.CreateGeneratorHelper().GenerateCodeFromType(codeType, writer, options);
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x000F6413 File Offset: 0x000F4613
		public virtual void GenerateCodeFromMember(CodeTypeMember member, TextWriter writer, CodeGeneratorOptions options)
		{
			throw new NotImplementedException(SR.GetString("NotSupported_CodeDomAPI"));
		}

		// Token: 0x06003BBF RID: 15295 RVA: 0x000F6424 File Offset: 0x000F4624
		public virtual CodeCompileUnit Parse(TextReader codeStream)
		{
			return this.CreateParserHelper().Parse(codeStream);
		}

		// Token: 0x06003BC0 RID: 15296 RVA: 0x000F6434 File Offset: 0x000F4634
		private ICodeCompiler CreateCompilerHelper()
		{
			ICodeCompiler codeCompiler = this.CreateCompiler();
			if (codeCompiler == null)
			{
				throw new NotImplementedException(SR.GetString("NotSupported_CodeDomAPI"));
			}
			return codeCompiler;
		}

		// Token: 0x06003BC1 RID: 15297 RVA: 0x000F645C File Offset: 0x000F465C
		private ICodeGenerator CreateGeneratorHelper()
		{
			ICodeGenerator codeGenerator = this.CreateGenerator();
			if (codeGenerator == null)
			{
				throw new NotImplementedException(SR.GetString("NotSupported_CodeDomAPI"));
			}
			return codeGenerator;
		}

		// Token: 0x06003BC2 RID: 15298 RVA: 0x000F6484 File Offset: 0x000F4684
		private ICodeParser CreateParserHelper()
		{
			ICodeParser codeParser = this.CreateParser();
			if (codeParser == null)
			{
				throw new NotImplementedException(SR.GetString("NotSupported_CodeDomAPI"));
			}
			return codeParser;
		}

		// Token: 0x06003BC3 RID: 15299 RVA: 0x000F64AC File Offset: 0x000F46AC
		internal static bool TryGetProbableCoreAssemblyFilePath(CompilerParameters parameters, out string coreAssemblyFilePath)
		{
			string text = null;
			char[] separator = new char[]
			{
				Path.DirectorySeparatorChar
			};
			string value = Path.Combine("Reference Assemblies", "Microsoft", "Framework");
			foreach (string text2 in parameters.ReferencedAssemblies)
			{
				if (Path.GetFileName(text2).Equals("mscorlib.dll", StringComparison.OrdinalIgnoreCase))
				{
					coreAssemblyFilePath = string.Empty;
					return false;
				}
				if (text2.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					string[] array = text2.Split(separator, StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < array.Length - 5; i++)
					{
						if (string.Equals(array[i], "Reference Assemblies", StringComparison.OrdinalIgnoreCase) && array[i + 4].StartsWith("v", StringComparison.OrdinalIgnoreCase))
						{
							if (text != null)
							{
								if (!string.Equals(text, Path.GetDirectoryName(text2), StringComparison.OrdinalIgnoreCase))
								{
									coreAssemblyFilePath = string.Empty;
									return false;
								}
							}
							else
							{
								text = Path.GetDirectoryName(text2);
							}
						}
					}
				}
			}
			if (text != null)
			{
				coreAssemblyFilePath = Path.Combine(text, "mscorlib.dll");
				return true;
			}
			coreAssemblyFilePath = string.Empty;
			return false;
		}
	}
}
