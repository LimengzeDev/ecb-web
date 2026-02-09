using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004E4 RID: 1252
	internal class CategorySample
	{
		// Token: 0x06002F61 RID: 12129 RVA: 0x000D59F4 File Offset: 0x000D3BF4
		internal unsafe CategorySample(byte[] data, CategoryEntry entry, PerformanceCounterLib library)
		{
			this.entry = entry;
			this.library = library;
			int nameIndex = entry.NameIndex;
			NativeMethods.PERF_DATA_BLOCK perf_DATA_BLOCK = new NativeMethods.PERF_DATA_BLOCK();
			fixed (byte* ptr = data)
			{
				IntPtr intPtr = new IntPtr((void*)ptr);
				Marshal.PtrToStructure(intPtr, perf_DATA_BLOCK);
				this.SystemFrequency = perf_DATA_BLOCK.PerfFreq;
				this.TimeStamp = perf_DATA_BLOCK.PerfTime;
				this.TimeStamp100nSec = perf_DATA_BLOCK.PerfTime100nSec;
				intPtr = (IntPtr)((long)intPtr + (long)perf_DATA_BLOCK.HeaderLength);
				int numObjectTypes = perf_DATA_BLOCK.NumObjectTypes;
				if (numObjectTypes == 0)
				{
					this.CounterTable = new Hashtable();
					this.InstanceNameTable = new Hashtable(StringComparer.OrdinalIgnoreCase);
					return;
				}
				NativeMethods.PERF_OBJECT_TYPE perf_OBJECT_TYPE = null;
				bool flag = false;
				for (int i = 0; i < numObjectTypes; i++)
				{
					perf_OBJECT_TYPE = new NativeMethods.PERF_OBJECT_TYPE();
					Marshal.PtrToStructure(intPtr, perf_OBJECT_TYPE);
					if (perf_OBJECT_TYPE.ObjectNameTitleIndex == nameIndex)
					{
						flag = true;
						break;
					}
					intPtr = (IntPtr)((long)intPtr + (long)perf_OBJECT_TYPE.TotalByteLength);
				}
				if (!flag)
				{
					throw new InvalidOperationException(SR.GetString("CantReadCategoryIndex", new object[]
					{
						nameIndex.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.CounterFrequency = perf_OBJECT_TYPE.PerfFreq;
				this.CounterTimeStamp = perf_OBJECT_TYPE.PerfTime;
				int numCounters = perf_OBJECT_TYPE.NumCounters;
				int numInstances = perf_OBJECT_TYPE.NumInstances;
				if (numInstances == -1)
				{
					this.IsMultiInstance = false;
				}
				else
				{
					this.IsMultiInstance = true;
				}
				intPtr = (IntPtr)((long)intPtr + (long)perf_OBJECT_TYPE.HeaderLength);
				CounterDefinitionSample[] array = new CounterDefinitionSample[numCounters];
				this.CounterTable = new Hashtable(numCounters);
				for (int j = 0; j < array.Length; j++)
				{
					NativeMethods.PERF_COUNTER_DEFINITION perf_COUNTER_DEFINITION = new NativeMethods.PERF_COUNTER_DEFINITION();
					Marshal.PtrToStructure(intPtr, perf_COUNTER_DEFINITION);
					array[j] = new CounterDefinitionSample(perf_COUNTER_DEFINITION, this, numInstances);
					intPtr = (IntPtr)((long)intPtr + (long)perf_COUNTER_DEFINITION.ByteLength);
					int counterType = array[j].CounterType;
					if (!PerformanceCounterLib.IsBaseCounter(counterType))
					{
						if (counterType != 1073742336)
						{
							this.CounterTable[array[j].NameIndex] = array[j];
						}
					}
					else if (j > 0)
					{
						array[j - 1].BaseCounterDefinitionSample = array[j];
					}
				}
				if (!this.IsMultiInstance)
				{
					this.InstanceNameTable = new Hashtable(1, StringComparer.OrdinalIgnoreCase);
					this.InstanceNameTable["systemdiagnosticsperfcounterlibsingleinstance"] = 0;
					for (int k = 0; k < array.Length; k++)
					{
						array[k].SetInstanceValue(0, intPtr);
					}
				}
				else
				{
					string[] array2 = null;
					this.InstanceNameTable = new Hashtable(numInstances, StringComparer.OrdinalIgnoreCase);
					for (int l = 0; l < numInstances; l++)
					{
						NativeMethods.PERF_INSTANCE_DEFINITION perf_INSTANCE_DEFINITION = new NativeMethods.PERF_INSTANCE_DEFINITION();
						Marshal.PtrToStructure(intPtr, perf_INSTANCE_DEFINITION);
						if (perf_INSTANCE_DEFINITION.ParentObjectTitleIndex > 0 && array2 == null)
						{
							array2 = this.GetInstanceNamesFromIndex(perf_INSTANCE_DEFINITION.ParentObjectTitleIndex);
						}
						string text;
						if (array2 != null && perf_INSTANCE_DEFINITION.ParentObjectInstance >= 0 && perf_INSTANCE_DEFINITION.ParentObjectInstance < array2.Length - 1)
						{
							text = array2[perf_INSTANCE_DEFINITION.ParentObjectInstance] + "/" + Marshal.PtrToStringUni((IntPtr)((long)intPtr + (long)perf_INSTANCE_DEFINITION.NameOffset));
						}
						else
						{
							text = Marshal.PtrToStringUni((IntPtr)((long)intPtr + (long)perf_INSTANCE_DEFINITION.NameOffset));
						}
						string key = text;
						int num = 1;
						while (this.InstanceNameTable.ContainsKey(key))
						{
							key = text + "#" + num.ToString(CultureInfo.InvariantCulture);
							num++;
						}
						this.InstanceNameTable[key] = l;
						intPtr = (IntPtr)((long)intPtr + (long)perf_INSTANCE_DEFINITION.ByteLength);
						for (int m = 0; m < array.Length; m++)
						{
							array[m].SetInstanceValue(l, intPtr);
						}
						intPtr = (IntPtr)((long)intPtr + (long)Marshal.ReadInt32(intPtr));
					}
				}
			}
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x000D5DEC File Offset: 0x000D3FEC
		internal unsafe string[] GetInstanceNamesFromIndex(int categoryIndex)
		{
			byte[] performanceData = this.library.GetPerformanceData(categoryIndex.ToString(CultureInfo.InvariantCulture));
			fixed (byte* ptr = performanceData)
			{
				IntPtr intPtr = new IntPtr((void*)ptr);
				NativeMethods.PERF_DATA_BLOCK perf_DATA_BLOCK = new NativeMethods.PERF_DATA_BLOCK();
				Marshal.PtrToStructure(intPtr, perf_DATA_BLOCK);
				intPtr = (IntPtr)((long)intPtr + (long)perf_DATA_BLOCK.HeaderLength);
				int numObjectTypes = perf_DATA_BLOCK.NumObjectTypes;
				NativeMethods.PERF_OBJECT_TYPE perf_OBJECT_TYPE = null;
				bool flag = false;
				for (int i = 0; i < numObjectTypes; i++)
				{
					perf_OBJECT_TYPE = new NativeMethods.PERF_OBJECT_TYPE();
					Marshal.PtrToStructure(intPtr, perf_OBJECT_TYPE);
					if (perf_OBJECT_TYPE.ObjectNameTitleIndex == categoryIndex)
					{
						flag = true;
						break;
					}
					intPtr = (IntPtr)((long)intPtr + (long)perf_OBJECT_TYPE.TotalByteLength);
				}
				if (!flag)
				{
					return new string[0];
				}
				int numCounters = perf_OBJECT_TYPE.NumCounters;
				int numInstances = perf_OBJECT_TYPE.NumInstances;
				intPtr = (IntPtr)((long)intPtr + (long)perf_OBJECT_TYPE.HeaderLength);
				if (numInstances == -1)
				{
					return new string[0];
				}
				CounterDefinitionSample[] array = new CounterDefinitionSample[numCounters];
				for (int j = 0; j < array.Length; j++)
				{
					NativeMethods.PERF_COUNTER_DEFINITION perf_COUNTER_DEFINITION = new NativeMethods.PERF_COUNTER_DEFINITION();
					Marshal.PtrToStructure(intPtr, perf_COUNTER_DEFINITION);
					intPtr = (IntPtr)((long)intPtr + (long)perf_COUNTER_DEFINITION.ByteLength);
				}
				string[] array2 = new string[numInstances];
				for (int k = 0; k < numInstances; k++)
				{
					NativeMethods.PERF_INSTANCE_DEFINITION perf_INSTANCE_DEFINITION = new NativeMethods.PERF_INSTANCE_DEFINITION();
					Marshal.PtrToStructure(intPtr, perf_INSTANCE_DEFINITION);
					array2[k] = Marshal.PtrToStringUni((IntPtr)((long)intPtr + (long)perf_INSTANCE_DEFINITION.NameOffset));
					intPtr = (IntPtr)((long)intPtr + (long)perf_INSTANCE_DEFINITION.ByteLength);
					intPtr = (IntPtr)((long)intPtr + (long)Marshal.ReadInt32(intPtr));
				}
				return array2;
			}
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x000D5F98 File Offset: 0x000D4198
		internal CounterDefinitionSample GetCounterDefinitionSample(string counter)
		{
			int i = 0;
			while (i < this.entry.CounterIndexes.Length)
			{
				int num = this.entry.CounterIndexes[i];
				string text = (string)this.library.NameTable[num];
				if (text != null && string.Compare(text, counter, StringComparison.OrdinalIgnoreCase) == 0)
				{
					CounterDefinitionSample counterDefinitionSample = (CounterDefinitionSample)this.CounterTable[num];
					if (counterDefinitionSample == null)
					{
						foreach (object obj in this.CounterTable.Values)
						{
							CounterDefinitionSample counterDefinitionSample2 = (CounterDefinitionSample)obj;
							if (counterDefinitionSample2.BaseCounterDefinitionSample != null && counterDefinitionSample2.BaseCounterDefinitionSample.NameIndex == num)
							{
								return counterDefinitionSample2.BaseCounterDefinitionSample;
							}
						}
						throw new InvalidOperationException(SR.GetString("CounterLayout"));
					}
					return counterDefinitionSample;
				}
				else
				{
					i++;
				}
			}
			throw new InvalidOperationException(SR.GetString("CantReadCounter", new object[]
			{
				counter
			}));
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x000D60C0 File Offset: 0x000D42C0
		internal InstanceDataCollectionCollection ReadCategory()
		{
			InstanceDataCollectionCollection instanceDataCollectionCollection = new InstanceDataCollectionCollection();
			for (int i = 0; i < this.entry.CounterIndexes.Length; i++)
			{
				int num = this.entry.CounterIndexes[i];
				string text = (string)this.library.NameTable[num];
				if (text != null && text != string.Empty)
				{
					CounterDefinitionSample counterDefinitionSample = (CounterDefinitionSample)this.CounterTable[num];
					if (counterDefinitionSample != null)
					{
						instanceDataCollectionCollection.Add(text, counterDefinitionSample.ReadInstanceData(text));
					}
				}
			}
			return instanceDataCollectionCollection;
		}

		// Token: 0x040027D2 RID: 10194
		internal readonly long SystemFrequency;

		// Token: 0x040027D3 RID: 10195
		internal readonly long TimeStamp;

		// Token: 0x040027D4 RID: 10196
		internal readonly long TimeStamp100nSec;

		// Token: 0x040027D5 RID: 10197
		internal readonly long CounterFrequency;

		// Token: 0x040027D6 RID: 10198
		internal readonly long CounterTimeStamp;

		// Token: 0x040027D7 RID: 10199
		internal Hashtable CounterTable;

		// Token: 0x040027D8 RID: 10200
		internal Hashtable InstanceNameTable;

		// Token: 0x040027D9 RID: 10201
		internal bool IsMultiInstance;

		// Token: 0x040027DA RID: 10202
		private CategoryEntry entry;

		// Token: 0x040027DB RID: 10203
		private PerformanceCounterLib library;
	}
}
