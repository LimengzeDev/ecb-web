using System;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x0200063E RID: 1598
	internal static class Error
	{
		// Token: 0x06004F28 RID: 20264 RVA: 0x00112EAC File Offset: 0x001110AC
		public static InvalidOperationException BindingBehavior_ValueNotFound(string fieldName)
		{
			string message = string.Format(CultureInfo.CurrentCulture, SR.GetString("BindingBehavior_ValueNotFound"), new object[]
			{
				fieldName
			});
			return new InvalidOperationException(message);
		}

		// Token: 0x06004F29 RID: 20265 RVA: 0x00112EE0 File Offset: 0x001110E0
		public static ArgumentException Common_TypeMustImplementInterface(Type providedType, Type requiredInterfaceType, string parameterName)
		{
			string message = string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_TypeMustImplementInterface"), new object[]
			{
				providedType,
				requiredInterfaceType
			});
			return new ArgumentException(message, parameterName);
		}

		// Token: 0x06004F2A RID: 20266 RVA: 0x00112F18 File Offset: 0x00111118
		public static ArgumentException GenericModelBinderProvider_ParameterMustSpecifyOpenGenericType(Type specifiedType, string parameterName)
		{
			string message = string.Format(CultureInfo.CurrentCulture, SR.GetString("GenericModelBinderProvider_ParameterMustSpecifyOpenGenericType"), new object[]
			{
				specifiedType
			});
			return new ArgumentException(message, parameterName);
		}

		// Token: 0x06004F2B RID: 20267 RVA: 0x00112F4C File Offset: 0x0011114C
		public static ArgumentException GenericModelBinderProvider_TypeArgumentCountMismatch(Type modelType, Type modelBinderType)
		{
			string message = string.Format(CultureInfo.CurrentCulture, SR.GetString("GenericModelBinderProvider_TypeArgumentCountMismatch"), new object[]
			{
				modelType,
				modelType.GetGenericArguments().Length,
				modelBinderType,
				modelBinderType.GetGenericArguments().Length
			});
			return new ArgumentException(message, "modelBinderType");
		}

		// Token: 0x06004F2C RID: 20268 RVA: 0x00112FA8 File Offset: 0x001111A8
		public static InvalidOperationException ModelBinderProviderCollection_BinderForTypeNotFound(Type modelType)
		{
			string message = string.Format(CultureInfo.CurrentCulture, SR.GetString("ModelBinderProviderCollection_BinderForTypeNotFound"), new object[]
			{
				modelType
			});
			return new InvalidOperationException(message);
		}

		// Token: 0x06004F2D RID: 20269 RVA: 0x00112FDC File Offset: 0x001111DC
		public static ArgumentException ModelBinderUtil_ModelCannotBeNull(Type expectedType)
		{
			string message = string.Format(CultureInfo.CurrentCulture, SR.GetString("ModelBinderUtil_ModelCannotBeNull"), new object[]
			{
				expectedType
			});
			return new ArgumentException(message, "bindingContext");
		}

		// Token: 0x06004F2E RID: 20270 RVA: 0x00113014 File Offset: 0x00111214
		public static ArgumentException ModelBinderUtil_ModelInstanceIsWrong(Type actualType, Type expectedType)
		{
			string message = string.Format(CultureInfo.CurrentCulture, SR.GetString("ModelBinderUtil_ModelInstanceIsWrong"), new object[]
			{
				actualType,
				expectedType
			});
			return new ArgumentException(message, "bindingContext");
		}

		// Token: 0x06004F2F RID: 20271 RVA: 0x0011304F File Offset: 0x0011124F
		public static ArgumentException ModelBinderUtil_ModelMetadataCannotBeNull()
		{
			return new ArgumentException(SR.GetString("ModelBinderUtil_ModelMetadataCannotBeNull"), "bindingContext");
		}

		// Token: 0x06004F30 RID: 20272 RVA: 0x00113068 File Offset: 0x00111268
		public static ArgumentException ModelBinderUtil_ModelTypeIsWrong(Type actualType, Type expectedType)
		{
			string message = string.Format(CultureInfo.CurrentCulture, SR.GetString("ModelBinderUtil_ModelTypeIsWrong"), new object[]
			{
				actualType,
				expectedType
			});
			return new ArgumentException(message, "bindingContext");
		}

		// Token: 0x06004F31 RID: 20273 RVA: 0x001130A3 File Offset: 0x001112A3
		public static InvalidOperationException ModelBindingContext_ModelMetadataMustBeSet()
		{
			return new InvalidOperationException(SR.GetString("ModelBindingContext_ModelMetadataMustBeSet"));
		}
	}
}
