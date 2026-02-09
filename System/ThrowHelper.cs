using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000039 RID: 57
	internal static class ThrowHelper
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x00010D3F File Offset: 0x0000EF3F
		internal static void ThrowWrongKeyTypeArgumentException(object key, Type targetType)
		{
			throw new ArgumentException(SR.GetString("Arg_WrongType", new object[]
			{
				key,
				targetType
			}), "key");
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00010D63 File Offset: 0x0000EF63
		internal static void ThrowWrongValueTypeArgumentException(object value, Type targetType)
		{
			throw new ArgumentException(SR.GetString("Arg_WrongType", new object[]
			{
				value,
				targetType
			}), "value");
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00010D87 File Offset: 0x0000EF87
		internal static void ThrowKeyNotFoundException()
		{
			throw new KeyNotFoundException();
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00010D8E File Offset: 0x0000EF8E
		internal static void ThrowArgumentException(ExceptionResource resource)
		{
			throw new ArgumentException(SR.GetString(ThrowHelper.GetResourceName(resource)));
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00010DA0 File Offset: 0x0000EFA0
		internal static void ThrowArgumentNullException(ExceptionArgument argument)
		{
			throw new ArgumentNullException(ThrowHelper.GetArgumentName(argument));
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00010DAD File Offset: 0x0000EFAD
		internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument)
		{
			throw new ArgumentOutOfRangeException(ThrowHelper.GetArgumentName(argument));
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00010DBA File Offset: 0x0000EFBA
		internal static void ThrowArgumentOutOfRangeException(ExceptionArgument argument, ExceptionResource resource)
		{
			throw new ArgumentOutOfRangeException(ThrowHelper.GetArgumentName(argument), SR.GetString(ThrowHelper.GetResourceName(resource)));
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00010DD2 File Offset: 0x0000EFD2
		internal static void ThrowInvalidOperationException(ExceptionResource resource)
		{
			throw new InvalidOperationException(SR.GetString(ThrowHelper.GetResourceName(resource)));
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00010DE4 File Offset: 0x0000EFE4
		internal static void ThrowSerializationException(ExceptionResource resource)
		{
			throw new SerializationException(SR.GetString(ThrowHelper.GetResourceName(resource)));
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00010DF6 File Offset: 0x0000EFF6
		internal static void ThrowNotSupportedException(ExceptionResource resource)
		{
			throw new NotSupportedException(SR.GetString(ThrowHelper.GetResourceName(resource)));
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00010E08 File Offset: 0x0000F008
		internal static void IfNullAndNullsAreIllegalThenThrow<T>(object value, ExceptionArgument argName)
		{
			if (value == null && default(T) != null)
			{
				ThrowHelper.ThrowArgumentNullException(argName);
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00010E30 File Offset: 0x0000F030
		internal static string GetArgumentName(ExceptionArgument argument)
		{
			string result;
			switch (argument)
			{
			case ExceptionArgument.obj:
				result = "obj";
				break;
			case ExceptionArgument.dictionary:
				result = "dictionary";
				break;
			case ExceptionArgument.array:
				result = "array";
				break;
			case ExceptionArgument.info:
				result = "info";
				break;
			case ExceptionArgument.key:
				result = "key";
				break;
			case ExceptionArgument.collection:
				result = "collection";
				break;
			case ExceptionArgument.match:
				result = "match";
				break;
			case ExceptionArgument.converter:
				result = "converter";
				break;
			case ExceptionArgument.queue:
				result = "queue";
				break;
			case ExceptionArgument.stack:
				result = "stack";
				break;
			case ExceptionArgument.capacity:
				result = "capacity";
				break;
			case ExceptionArgument.index:
				result = "index";
				break;
			case ExceptionArgument.startIndex:
				result = "startIndex";
				break;
			case ExceptionArgument.value:
				result = "value";
				break;
			case ExceptionArgument.count:
				result = "count";
				break;
			case ExceptionArgument.arrayIndex:
				result = "arrayIndex";
				break;
			case ExceptionArgument.item:
				result = "item";
				break;
			default:
				return string.Empty;
			}
			return result;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00010F20 File Offset: 0x0000F120
		internal static string GetResourceName(ExceptionResource resource)
		{
			switch (resource)
			{
			case ExceptionResource.Argument_ImplementIComparable:
				return "Argument_ImplementIComparable";
			case ExceptionResource.ArgumentOutOfRange_NeedNonNegNum:
				return "ArgumentOutOfRange_NeedNonNegNum";
			case ExceptionResource.ArgumentOutOfRange_NeedNonNegNumRequired:
				return "ArgumentOutOfRange_NeedNonNegNumRequired";
			case ExceptionResource.Arg_ArrayPlusOffTooSmall:
				return "Arg_ArrayPlusOffTooSmall";
			case ExceptionResource.Argument_AddingDuplicate:
				return "Argument_AddingDuplicate";
			case ExceptionResource.Serialization_InvalidOnDeser:
				return "Serialization_InvalidOnDeser";
			case ExceptionResource.Serialization_MismatchedCount:
				return "Serialization_MismatchedCount";
			case ExceptionResource.Serialization_MissingValues:
				return "Serialization_MissingValues";
			case ExceptionResource.Arg_RankMultiDimNotSupported:
				return "Arg_MultiRank";
			case ExceptionResource.Arg_NonZeroLowerBound:
				return "Arg_NonZeroLowerBound";
			case ExceptionResource.Argument_InvalidArrayType:
				return "Invalid_Array_Type";
			case ExceptionResource.NotSupported_KeyCollectionSet:
				return "NotSupported_KeyCollectionSet";
			case ExceptionResource.ArgumentOutOfRange_SmallCapacity:
				return "ArgumentOutOfRange_SmallCapacity";
			case ExceptionResource.ArgumentOutOfRange_Index:
				return "ArgumentOutOfRange_Index";
			case ExceptionResource.Argument_InvalidOffLen:
				return "Argument_InvalidOffLen";
			case ExceptionResource.InvalidOperation_CannotRemoveFromStackOrQueue:
				return "InvalidOperation_CannotRemoveFromStackOrQueue";
			case ExceptionResource.InvalidOperation_EmptyCollection:
				return "InvalidOperation_EmptyCollection";
			case ExceptionResource.InvalidOperation_EmptyQueue:
				return "InvalidOperation_EmptyQueue";
			case ExceptionResource.InvalidOperation_EnumOpCantHappen:
				return "InvalidOperation_EnumOpCantHappen";
			case ExceptionResource.InvalidOperation_EnumFailedVersion:
				return "InvalidOperation_EnumFailedVersion";
			case ExceptionResource.InvalidOperation_EmptyStack:
				return "InvalidOperation_EmptyStack";
			case ExceptionResource.InvalidOperation_EnumNotStarted:
				return "InvalidOperation_EnumNotStarted";
			case ExceptionResource.InvalidOperation_EnumEnded:
				return "InvalidOperation_EnumEnded";
			case ExceptionResource.NotSupported_SortedListNestedWrite:
				return "NotSupported_SortedListNestedWrite";
			case ExceptionResource.NotSupported_ValueCollectionSet:
				return "NotSupported_ValueCollectionSet";
			}
			return string.Empty;
		}
	}
}
