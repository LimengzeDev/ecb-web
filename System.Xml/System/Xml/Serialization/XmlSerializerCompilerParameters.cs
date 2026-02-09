using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Xml.Serialization.Configuration;

namespace System.Xml.Serialization
{
	// Token: 0x0200013C RID: 316
	internal sealed class XmlSerializerCompilerParameters
	{
		// Token: 0x060016E4 RID: 5860 RVA: 0x00065E73 File Offset: 0x00064073
		private XmlSerializerCompilerParameters(CompilerParameters parameters, bool needTempDirAccess)
		{
			this.needTempDirAccess = needTempDirAccess;
			this.parameters = parameters;
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060016E5 RID: 5861 RVA: 0x00065E89 File Offset: 0x00064089
		internal bool IsNeedTempDirAccess
		{
			get
			{
				return this.needTempDirAccess;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060016E6 RID: 5862 RVA: 0x00065E91 File Offset: 0x00064091
		internal CompilerParameters CodeDomParameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x00065E9C File Offset: 0x0006409C
		internal static XmlSerializerCompilerParameters Create(string location)
		{
			CompilerParameters compilerParameters = new CompilerParameters();
			compilerParameters.GenerateInMemory = true;
			if (string.IsNullOrEmpty(location))
			{
				XmlSerializerSection xmlSerializerSection = ConfigurationManager.GetSection(ConfigurationStrings.XmlSerializerSectionPath) as XmlSerializerSection;
				location = ((xmlSerializerSection == null) ? location : xmlSerializerSection.TempFilesLocation);
				if (!string.IsNullOrEmpty(location))
				{
					location = location.Trim();
				}
			}
			compilerParameters.TempFiles = new TempFileCollection(location);
			return new XmlSerializerCompilerParameters(compilerParameters, string.IsNullOrEmpty(location));
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x00065F04 File Offset: 0x00064104
		internal static XmlSerializerCompilerParameters Create(CompilerParameters parameters, bool needTempDirAccess)
		{
			return new XmlSerializerCompilerParameters(parameters, needTempDirAccess);
		}

		// Token: 0x04000AA8 RID: 2728
		private bool needTempDirAccess;

		// Token: 0x04000AA9 RID: 2729
		private CompilerParameters parameters;
	}
}
