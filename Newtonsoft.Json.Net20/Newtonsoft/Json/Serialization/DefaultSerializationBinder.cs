using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200004E RID: 78
	public class DefaultSerializationBinder : SerializationBinder
	{
		// Token: 0x06000428 RID: 1064 RVA: 0x00010CE8 File Offset: 0x0000EEE8
		public override Type BindToType(string assemblyName, string typeName)
		{
			if (assemblyName == null)
			{
				return Type.GetType(typeName);
			}
			Assembly assembly = Assembly.Load(assemblyName);
			if (assembly == null)
			{
				throw new JsonSerializationException("Could not load assembly '{0}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					assemblyName
				}));
			}
			Type type = assembly.GetType(typeName);
			if (type == null)
			{
				throw new JsonSerializationException("Could not find type '{0}'.".FormatWith(CultureInfo.InvariantCulture, new object[]
				{
					typeName
				}));
			}
			return type;
		}

		// Token: 0x04000110 RID: 272
		internal static readonly DefaultSerializationBinder Instance = new DefaultSerializationBinder();
	}
}
