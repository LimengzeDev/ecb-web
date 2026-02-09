using System;
using System.Reflection;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000AC RID: 172
	public static class MessageUtil
	{
		// Token: 0x06000B9E RID: 2974 RVA: 0x0001BF40 File Offset: 0x0001A140
		public static IMessage GetDefaultMessage(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type", "No type specified.");
			}
			if (type.IsAbstract || type.IsGenericTypeDefinition)
			{
				throw new ArgumentException("Unable to get a default message for an abstract or generic type (" + type.FullName + ")");
			}
			if (!typeof(IMessage).IsAssignableFrom(type))
			{
				throw new ArgumentException("Unable to get a default message for non-message type (" + type.FullName + ")");
			}
			PropertyInfo property = type.GetProperty("DefaultInstance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (property == null)
			{
				throw new ArgumentException(type.FullName + " doesn't have a static DefaultInstance property");
			}
			if (property.PropertyType != type)
			{
				throw new ArgumentException(type.FullName + ".DefaultInstance property is of the wrong type");
			}
			return (IMessage)property.GetValue(null, null);
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0001C00C File Offset: 0x0001A20C
		public static IMessage GetDefaultMessage(string typeName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName", "No type name specified.");
			}
			Type type = Type.GetType(typeName);
			if (type == null)
			{
				throw new ArgumentException("Unable to load type " + typeName);
			}
			return MessageUtil.GetDefaultMessage(type);
		}
	}
}
