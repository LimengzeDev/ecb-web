using System;

namespace System.CodeDom.Compiler
{
	// Token: 0x0200067B RID: 1659
	[Flags]
	[Serializable]
	public enum GeneratorSupport
	{
		// Token: 0x04002C7C RID: 11388
		ArraysOfArrays = 1,
		// Token: 0x04002C7D RID: 11389
		EntryPointMethod = 2,
		// Token: 0x04002C7E RID: 11390
		GotoStatements = 4,
		// Token: 0x04002C7F RID: 11391
		MultidimensionalArrays = 8,
		// Token: 0x04002C80 RID: 11392
		StaticConstructors = 16,
		// Token: 0x04002C81 RID: 11393
		TryCatchStatements = 32,
		// Token: 0x04002C82 RID: 11394
		ReturnTypeAttributes = 64,
		// Token: 0x04002C83 RID: 11395
		DeclareValueTypes = 128,
		// Token: 0x04002C84 RID: 11396
		DeclareEnums = 256,
		// Token: 0x04002C85 RID: 11397
		DeclareDelegates = 512,
		// Token: 0x04002C86 RID: 11398
		DeclareInterfaces = 1024,
		// Token: 0x04002C87 RID: 11399
		DeclareEvents = 2048,
		// Token: 0x04002C88 RID: 11400
		AssemblyAttributes = 4096,
		// Token: 0x04002C89 RID: 11401
		ParameterAttributes = 8192,
		// Token: 0x04002C8A RID: 11402
		ReferenceParameters = 16384,
		// Token: 0x04002C8B RID: 11403
		ChainedConstructorArguments = 32768,
		// Token: 0x04002C8C RID: 11404
		NestedTypes = 65536,
		// Token: 0x04002C8D RID: 11405
		MultipleInterfaceMembers = 131072,
		// Token: 0x04002C8E RID: 11406
		PublicStaticMembers = 262144,
		// Token: 0x04002C8F RID: 11407
		ComplexExpressions = 524288,
		// Token: 0x04002C90 RID: 11408
		Win32Resources = 1048576,
		// Token: 0x04002C91 RID: 11409
		Resources = 2097152,
		// Token: 0x04002C92 RID: 11410
		PartialTypes = 4194304,
		// Token: 0x04002C93 RID: 11411
		GenericTypeReference = 8388608,
		// Token: 0x04002C94 RID: 11412
		GenericTypeDeclaration = 16777216,
		// Token: 0x04002C95 RID: 11413
		DeclareIndexerProperties = 33554432
	}
}
