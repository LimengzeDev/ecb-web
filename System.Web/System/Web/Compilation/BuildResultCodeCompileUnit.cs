using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x0200081E RID: 2078
	internal class BuildResultCodeCompileUnit : BuildResult
	{
		// Token: 0x0600636A RID: 25450 RVA: 0x0015B9C8 File Offset: 0x00159BC8
		internal BuildResultCodeCompileUnit()
		{
		}

		// Token: 0x0600636B RID: 25451 RVA: 0x0015C230 File Offset: 0x0015A430
		internal BuildResultCodeCompileUnit(Type codeDomProviderType, CodeCompileUnit codeCompileUnit, CompilerParameters compilerParameters, IDictionary linePragmasTable)
		{
			this._codeDomProviderType = codeDomProviderType;
			this._codeCompileUnit = codeCompileUnit;
			this._compilerParameters = compilerParameters;
			this._linePragmasTable = linePragmasTable;
		}

		// Token: 0x17001C24 RID: 7204
		// (get) Token: 0x0600636C RID: 25452 RVA: 0x0015C255 File Offset: 0x0015A455
		internal Type CodeDomProviderType
		{
			get
			{
				return this._codeDomProviderType;
			}
		}

		// Token: 0x17001C25 RID: 7205
		// (get) Token: 0x0600636D RID: 25453 RVA: 0x0015C25D File Offset: 0x0015A45D
		internal CodeCompileUnit CodeCompileUnit
		{
			get
			{
				return this._codeCompileUnit;
			}
		}

		// Token: 0x17001C26 RID: 7206
		// (get) Token: 0x0600636E RID: 25454 RVA: 0x0015C265 File Offset: 0x0015A465
		internal CompilerParameters CompilerParameters
		{
			get
			{
				return this._compilerParameters;
			}
		}

		// Token: 0x17001C27 RID: 7207
		// (get) Token: 0x0600636F RID: 25455 RVA: 0x0015C26D File Offset: 0x0015A46D
		internal IDictionary LinePragmasTable
		{
			get
			{
				return this._linePragmasTable;
			}
		}

		// Token: 0x17001C28 RID: 7208
		// (get) Token: 0x06006370 RID: 25456 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal override bool CacheToDisk
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06006371 RID: 25457 RVA: 0x0015C275 File Offset: 0x0015A475
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCodeCompileUnit;
		}

		// Token: 0x06006372 RID: 25458 RVA: 0x0015C278 File Offset: 0x0015A478
		private string GetPreservationFileName()
		{
			return this._cacheKey + ".ccu";
		}

		// Token: 0x06006373 RID: 25459 RVA: 0x0015C28C File Offset: 0x0015A48C
		protected override void ComputeHashCode(HashCodeCombiner hashCodeCombiner)
		{
			base.ComputeHashCode(hashCodeCombiner);
			CompilationSection compilationConfig = MTConfigUtil.GetCompilationConfig(base.VirtualPath);
			hashCodeCombiner.AddObject(compilationConfig.RecompilationHash);
			PagesSection pagesConfig = MTConfigUtil.GetPagesConfig(base.VirtualPath);
			hashCodeCombiner.AddObject(Util.GetRecompilationHash(pagesConfig));
		}

		// Token: 0x06006374 RID: 25460 RVA: 0x0015C2D0 File Offset: 0x0015A4D0
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			string text = pfr.GetAttribute("CCUpreservationFileName");
			text = Path.Combine(HttpRuntime.CodegenDirInternal, text);
			using (FileStream fileStream = File.Open(text, FileMode.Open))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				this._codeCompileUnit = (binaryFormatter.Deserialize(fileStream) as CodeCompileUnit);
				this._codeDomProviderType = (Type)binaryFormatter.Deserialize(fileStream);
				this._compilerParameters = (CompilerParameters)binaryFormatter.Deserialize(fileStream);
				this._linePragmasTable = (binaryFormatter.Deserialize(fileStream) as IDictionary);
			}
		}

		// Token: 0x06006375 RID: 25461 RVA: 0x0015C370 File Offset: 0x0015A570
		internal void SetCacheKey(string cacheKey)
		{
			this._cacheKey = cacheKey;
		}

		// Token: 0x06006376 RID: 25462 RVA: 0x0015C37C File Offset: 0x0015A57C
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			string text = this.GetPreservationFileName();
			pfw.SetAttribute("CCUpreservationFileName", text);
			text = Path.Combine(HttpRuntime.CodegenDirInternal, text);
			using (FileStream fileStream = File.Open(text, FileMode.Create))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				if (this._codeCompileUnit != null)
				{
					binaryFormatter.Serialize(fileStream, this._codeCompileUnit);
				}
				else
				{
					binaryFormatter.Serialize(fileStream, new object());
				}
				binaryFormatter.Serialize(fileStream, this._codeDomProviderType);
				binaryFormatter.Serialize(fileStream, this._compilerParameters);
				if (this._linePragmasTable != null)
				{
					binaryFormatter.Serialize(fileStream, this._linePragmasTable);
				}
				else
				{
					binaryFormatter.Serialize(fileStream, new object());
				}
			}
		}

		// Token: 0x06006377 RID: 25463 RVA: 0x0015C43C File Offset: 0x0015A63C
		internal override void RemoveOutOfDateResources(PreservationFileReader pfr)
		{
			string text = pfr.GetAttribute("CCUpreservationFileName");
			text = Path.Combine(HttpRuntime.CodegenDirInternal, text);
			File.Delete(text);
		}

		// Token: 0x04003381 RID: 13185
		private Type _codeDomProviderType;

		// Token: 0x04003382 RID: 13186
		private CodeCompileUnit _codeCompileUnit;

		// Token: 0x04003383 RID: 13187
		private CompilerParameters _compilerParameters;

		// Token: 0x04003384 RID: 13188
		private IDictionary _linePragmasTable;

		// Token: 0x04003385 RID: 13189
		private string _cacheKey;

		// Token: 0x04003386 RID: 13190
		private const string fileNameAttribute = "CCUpreservationFileName";
	}
}
