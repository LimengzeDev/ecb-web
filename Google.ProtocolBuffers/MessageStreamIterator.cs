using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000AA RID: 170
	public class MessageStreamIterator<TMessage> : IEnumerable<TMessage>, IEnumerable where TMessage : IMessage<TMessage>
	{
		// Token: 0x06000B8F RID: 2959 RVA: 0x0001B9A0 File Offset: 0x00019BA0
		private static Func<CodedInputStream, ExtensionRegistry, TMessage> BuildMessageReader()
		{
			try
			{
				Type type = MessageStreamIterator<TMessage>.FindBuilderType();
				MethodInfo method = typeof(TMessage).GetMethod("CreateBuilder", MessageStreamIterator<TMessage>.EmptyTypes);
				Delegate firstArgument = Delegate.CreateDelegate(typeof(Func<>).MakeGenericType(new Type[]
				{
					type
				}), null, method);
				MethodInfo method2 = typeof(MessageStreamIterator<TMessage>).GetMethod("BuildImpl", BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(new Type[]
				{
					typeof(TMessage),
					type
				});
				return (Func<CodedInputStream, ExtensionRegistry, TMessage>)Delegate.CreateDelegate(typeof(Func<CodedInputStream, ExtensionRegistry, TMessage>), firstArgument, method2);
			}
			catch (ArgumentException ex)
			{
				MessageStreamIterator<TMessage>.typeInitializationException = ex;
			}
			catch (InvalidOperationException ex2)
			{
				MessageStreamIterator<TMessage>.typeInitializationException = ex2;
			}
			catch (InvalidCastException ex3)
			{
				MessageStreamIterator<TMessage>.typeInitializationException = ex3;
			}
			return null;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0001BA94 File Offset: 0x00019C94
		private static Type FindBuilderType()
		{
			MethodInfo method = typeof(TMessage).GetMethod("CreateBuilder", MessageStreamIterator<TMessage>.EmptyTypes);
			if (method == null)
			{
				throw new ArgumentException("Message type " + typeof(TMessage).FullName + " has no CreateBuilder method.");
			}
			if (method.ReturnType == typeof(void))
			{
				throw new ArgumentException("CreateBuilder method in " + typeof(TMessage).FullName + " has void return type");
			}
			Type returnType = method.ReturnType;
			Type type = typeof(IMessage<, >).MakeGenericType(new Type[]
			{
				typeof(TMessage),
				returnType
			});
			Type type2 = typeof(IBuilder<, >).MakeGenericType(new Type[]
			{
				typeof(TMessage),
				returnType
			});
			if (Array.IndexOf<Type>(typeof(TMessage).GetInterfaces(), type) == -1)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Message type ",
					typeof(TMessage),
					" doesn't implement ",
					type.FullName
				}));
			}
			if (Array.IndexOf<Type>(returnType.GetInterfaces(), type2) == -1)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Builder type ",
					typeof(TMessage),
					" doesn't implement ",
					type2.FullName
				}));
			}
			return returnType;
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0001BC20 File Offset: 0x00019E20
		private static TMessage BuildImpl<TMessage2, TBuilder>(Func<TBuilder> builderBuilder, CodedInputStream input, ExtensionRegistry registry) where TMessage2 : TMessage, IMessage<TMessage2, TBuilder> where TBuilder : IBuilder<TMessage2, TBuilder>
		{
			TBuilder tbuilder = builderBuilder();
			input.ReadMessage(tbuilder, registry);
			return (TMessage)((object)tbuilder.Build());
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0001BC58 File Offset: 0x00019E58
		private MessageStreamIterator(StreamProvider streamProvider, ExtensionRegistry extensionRegistry, int sizeLimit)
		{
			if (MessageStreamIterator<TMessage>.messageReader == null)
			{
				throw MessageStreamIterator<TMessage>.typeInitializationException;
			}
			this.streamProvider = streamProvider;
			this.extensionRegistry = extensionRegistry;
			this.sizeLimit = sizeLimit;
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0001BC82 File Offset: 0x00019E82
		private MessageStreamIterator(StreamProvider streamProvider, ExtensionRegistry extensionRegistry) : this(streamProvider, extensionRegistry, 67108864)
		{
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0001BC91 File Offset: 0x00019E91
		public MessageStreamIterator<TMessage> WithExtensionRegistry(ExtensionRegistry newRegistry)
		{
			return new MessageStreamIterator<TMessage>(this.streamProvider, newRegistry, this.sizeLimit);
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0001BCA5 File Offset: 0x00019EA5
		public MessageStreamIterator<TMessage> WithSizeLimit(int newSizeLimit)
		{
			return new MessageStreamIterator<TMessage>(this.streamProvider, this.extensionRegistry, newSizeLimit);
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0001BCD0 File Offset: 0x00019ED0
		public static MessageStreamIterator<TMessage> FromFile(string file)
		{
			return new MessageStreamIterator<TMessage>(() => File.OpenRead(file), ExtensionRegistry.Empty);
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0001BD00 File Offset: 0x00019F00
		public static MessageStreamIterator<TMessage> FromStreamProvider(StreamProvider streamProvider)
		{
			return new MessageStreamIterator<TMessage>(streamProvider, ExtensionRegistry.Empty);
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0001BEBC File Offset: 0x0001A0BC
		public IEnumerator<TMessage> GetEnumerator()
		{
			using (Stream stream = this.streamProvider())
			{
				CodedInputStream input = CodedInputStream.CreateInstance(stream);
				input.SetSizeLimit(this.sizeLimit);
				uint tag;
				string name;
				while (input.ReadTag(out tag, out name))
				{
					if ((tag != 0U || !(name == "item")) && tag != MessageStreamIterator<TMessage>.ExpectedTag)
					{
						throw InvalidProtocolBufferException.InvalidMessageStreamTag();
					}
					yield return MessageStreamIterator<TMessage>.messageReader(input, this.extensionRegistry);
					input.ResetSizeCounter();
				}
			}
			yield break;
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0001BED8 File Offset: 0x0001A0D8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040002AA RID: 682
		private readonly StreamProvider streamProvider;

		// Token: 0x040002AB RID: 683
		private readonly ExtensionRegistry extensionRegistry;

		// Token: 0x040002AC RID: 684
		private readonly int sizeLimit;

		// Token: 0x040002AD RID: 685
		private static readonly Type[] EmptyTypes = new Type[0];

		// Token: 0x040002AE RID: 686
		private static readonly Func<CodedInputStream, ExtensionRegistry, TMessage> messageReader = MessageStreamIterator<TMessage>.BuildMessageReader();

		// Token: 0x040002AF RID: 687
		private static Exception typeInitializationException;

		// Token: 0x040002B0 RID: 688
		private static readonly uint ExpectedTag = WireFormat.MakeTag(1, WireFormat.WireType.LengthDelimited);
	}
}
