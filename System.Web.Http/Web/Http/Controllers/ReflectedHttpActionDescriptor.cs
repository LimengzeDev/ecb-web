using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using System.Web.Http.Internal;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers
{
	// Token: 0x0200003A RID: 58
	public class ReflectedHttpActionDescriptor : HttpActionDescriptor
	{
		// Token: 0x06000147 RID: 327 RVA: 0x00006958 File Offset: 0x00004B58
		public ReflectedHttpActionDescriptor()
		{
			this._parameters = new Lazy<Collection<HttpParameterDescriptor>>(() => this.InitializeParameterDescriptors());
			this._supportedHttpMethods = new Collection<HttpMethod>();
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000699C File Offset: 0x00004B9C
		public ReflectedHttpActionDescriptor(HttpControllerDescriptor controllerDescriptor, MethodInfo methodInfo) : base(controllerDescriptor)
		{
			if (methodInfo == null)
			{
				throw Error.ArgumentNull("methodInfo");
			}
			this.InitializeProperties(methodInfo);
			this._parameters = new Lazy<Collection<HttpParameterDescriptor>>(() => this.InitializeParameterDescriptors());
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000149 RID: 329 RVA: 0x000069E9 File Offset: 0x00004BE9
		// (set) Token: 0x0600014A RID: 330 RVA: 0x000069F1 File Offset: 0x00004BF1
		internal IActionMethodSelector[] CacheAttrsIActionMethodSelector { get; private set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600014B RID: 331 RVA: 0x000069FA File Offset: 0x00004BFA
		public override string ActionName
		{
			get
			{
				return this._actionName;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00006A02 File Offset: 0x00004C02
		public override Collection<HttpMethod> SupportedHttpMethods
		{
			get
			{
				return this._supportedHttpMethods;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00006A0A File Offset: 0x00004C0A
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00006A12 File Offset: 0x00004C12
		public MethodInfo MethodInfo
		{
			get
			{
				return this._methodInfo;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this.InitializeProperties(value);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00006A2A File Offset: 0x00004C2A
		public override Type ReturnType
		{
			get
			{
				return this._returnType;
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00006A32 File Offset: 0x00004C32
		public override Collection<T> GetCustomAttributes<T>()
		{
			return new Collection<T>(TypeHelper.OfType<T>(this._attrCached));
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00006A94 File Offset: 0x00004C94
		public override Task<object> ExecuteAsync(HttpControllerContext controllerContext, IDictionary<string, object> arguments, CancellationToken cancellationToken)
		{
			if (controllerContext == null)
			{
				throw Error.ArgumentNull("controllerContext");
			}
			if (arguments == null)
			{
				throw Error.ArgumentNull("arguments");
			}
			return TaskHelpers.RunSynchronously<object>(delegate()
			{
				object[] arguments2 = this.PrepareParameters(arguments, controllerContext);
				return this._actionExecutor.Value.Execute(controllerContext.Controller, arguments2);
			}, cancellationToken);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006AF4 File Offset: 0x00004CF4
		public override Collection<IFilter> GetFilters()
		{
			return new Collection<IFilter>(this.GetCustomAttributes<IFilter>().Concat(base.GetFilters()).ToList<IFilter>());
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006B11 File Offset: 0x00004D11
		public override Collection<HttpParameterDescriptor> GetParameters()
		{
			return this._parameters.Value;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006B2C File Offset: 0x00004D2C
		private void InitializeProperties(MethodInfo methodInfo)
		{
			this._methodInfo = methodInfo;
			this._returnType = ReflectedHttpActionDescriptor.GetReturnType(methodInfo);
			this._actionExecutor = new Lazy<ReflectedHttpActionDescriptor.ActionExecutor>(() => ReflectedHttpActionDescriptor.InitializeActionExecutor(this._methodInfo));
			MemberInfo methodInfo2 = this._methodInfo;
			bool inherit = true;
			this._attrCached = methodInfo2.GetCustomAttributes(inherit);
			this.CacheAttrsIActionMethodSelector = this._attrCached.OfType<IActionMethodSelector>().ToArray<IActionMethodSelector>();
			this._actionName = ReflectedHttpActionDescriptor.GetActionName(this._methodInfo, this._attrCached);
			this._supportedHttpMethods = ReflectedHttpActionDescriptor.GetSupportedHttpMethods(this._methodInfo, this._attrCached);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00006BBC File Offset: 0x00004DBC
		internal static Type GetReturnType(MethodInfo methodInfo)
		{
			Type type = methodInfo.ReturnType;
			if (typeof(Task).IsAssignableFrom(type))
			{
				type = TypeHelper.GetTaskInnerTypeOrNull(methodInfo.ReturnType);
			}
			if (type == typeof(void))
			{
				type = null;
			}
			return type;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00006C0C File Offset: 0x00004E0C
		private Collection<HttpParameterDescriptor> InitializeParameterDescriptors()
		{
			List<HttpParameterDescriptor> list = (from item in this._methodInfo.GetParameters()
			select new ReflectedHttpParameterDescriptor(this, item)).ToList<HttpParameterDescriptor>();
			return new Collection<HttpParameterDescriptor>(list);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00006C44 File Offset: 0x00004E44
		private object[] PrepareParameters(IDictionary<string, object> parameters, HttpControllerContext controllerContext)
		{
			if (this._parameters.Value.Count == 0)
			{
				return ReflectedHttpActionDescriptor._empty;
			}
			ParameterInfo[] parameters2 = this.MethodInfo.GetParameters();
			int num = parameters2.Length;
			object[] array = new object[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this.ExtractParameterFromDictionary(parameters2[i], parameters, controllerContext);
			}
			return array;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00006C9C File Offset: 0x00004E9C
		private object ExtractParameterFromDictionary(ParameterInfo parameterInfo, IDictionary<string, object> parameters, HttpControllerContext controllerContext)
		{
			object obj;
			if (!parameters.TryGetValue(parameterInfo.Name, out obj))
			{
				throw new HttpResponseException(controllerContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, SRResources.BadRequest, Error.Format(SRResources.ReflectedActionDescriptor_ParameterNotInDictionary, new object[]
				{
					parameterInfo.Name,
					parameterInfo.ParameterType,
					this.MethodInfo,
					this.MethodInfo.DeclaringType
				})));
			}
			if (obj == null && !TypeHelper.TypeAllowsNullValue(parameterInfo.ParameterType))
			{
				throw new HttpResponseException(controllerContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, SRResources.BadRequest, Error.Format(SRResources.ReflectedActionDescriptor_ParameterCannotBeNull, new object[]
				{
					parameterInfo.Name,
					parameterInfo.ParameterType,
					this.MethodInfo,
					this.MethodInfo.DeclaringType
				})));
			}
			if (obj != null && !parameterInfo.ParameterType.IsInstanceOfType(obj))
			{
				throw new HttpResponseException(controllerContext.Request.CreateErrorResponse(HttpStatusCode.BadRequest, SRResources.BadRequest, Error.Format(SRResources.ReflectedActionDescriptor_ParameterValueHasWrongType, new object[]
				{
					parameterInfo.Name,
					this.MethodInfo,
					this.MethodInfo.DeclaringType,
					obj.GetType(),
					parameterInfo.ParameterType
				})));
			}
			return obj;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00006DE8 File Offset: 0x00004FE8
		private static string GetActionName(MethodInfo methodInfo, object[] actionAttributes)
		{
			ActionNameAttribute actionNameAttribute = TypeHelper.OfType<ActionNameAttribute>(actionAttributes).FirstOrDefault<ActionNameAttribute>();
			if (actionNameAttribute == null)
			{
				return methodInfo.Name;
			}
			return actionNameAttribute.Name;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00006E14 File Offset: 0x00005014
		private static Collection<HttpMethod> GetSupportedHttpMethods(MethodInfo methodInfo, object[] actionAttributes)
		{
			Collection<HttpMethod> collection = new Collection<HttpMethod>();
			ICollection<IActionHttpMethodProvider> collection2 = TypeHelper.OfType<IActionHttpMethodProvider>(actionAttributes);
			if (collection2.Count > 0)
			{
				using (IEnumerator<IActionHttpMethodProvider> enumerator = collection2.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IActionHttpMethodProvider actionHttpMethodProvider = enumerator.Current;
						foreach (HttpMethod item in actionHttpMethodProvider.HttpMethods)
						{
							collection.Add(item);
						}
					}
					goto IL_B5;
				}
			}
			for (int i = 0; i < ReflectedHttpActionDescriptor._supportedHttpMethodsByConvention.Length; i++)
			{
				if (methodInfo.Name.StartsWith(ReflectedHttpActionDescriptor._supportedHttpMethodsByConvention[i].Method, StringComparison.OrdinalIgnoreCase))
				{
					collection.Add(ReflectedHttpActionDescriptor._supportedHttpMethodsByConvention[i]);
					break;
				}
			}
			IL_B5:
			if (collection.Count == 0)
			{
				collection.Add(HttpMethod.Post);
			}
			return collection;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00006F08 File Offset: 0x00005108
		private static ReflectedHttpActionDescriptor.ActionExecutor InitializeActionExecutor(MethodInfo methodInfo)
		{
			if (methodInfo.ContainsGenericParameters)
			{
				throw Error.InvalidOperation(SRResources.ReflectedHttpActionDescriptor_CannotCallOpenGenericMethods, new object[]
				{
					methodInfo,
					methodInfo.ReflectedType.FullName
				});
			}
			return new ReflectedHttpActionDescriptor.ActionExecutor(methodInfo);
		}

		// Token: 0x0400005D RID: 93
		private static readonly object[] _empty = new object[0];

		// Token: 0x0400005E RID: 94
		private readonly Lazy<Collection<HttpParameterDescriptor>> _parameters;

		// Token: 0x0400005F RID: 95
		private Lazy<ReflectedHttpActionDescriptor.ActionExecutor> _actionExecutor;

		// Token: 0x04000060 RID: 96
		private MethodInfo _methodInfo;

		// Token: 0x04000061 RID: 97
		private Type _returnType;

		// Token: 0x04000062 RID: 98
		private string _actionName;

		// Token: 0x04000063 RID: 99
		private Collection<HttpMethod> _supportedHttpMethods;

		// Token: 0x04000064 RID: 100
		private object[] _attrCached;

		// Token: 0x04000065 RID: 101
		private static readonly HttpMethod[] _supportedHttpMethodsByConvention = new HttpMethod[]
		{
			HttpMethod.Get,
			HttpMethod.Post,
			HttpMethod.Put,
			HttpMethod.Delete,
			HttpMethod.Head,
			HttpMethod.Options,
			new HttpMethod("PATCH")
		};

		// Token: 0x0200003B RID: 59
		private sealed class ActionExecutor
		{
			// Token: 0x06000161 RID: 353 RVA: 0x00006FAA File Offset: 0x000051AA
			public ActionExecutor(MethodInfo methodInfo)
			{
				this._executor = ReflectedHttpActionDescriptor.ActionExecutor.GetExecutor(methodInfo);
			}

			// Token: 0x06000162 RID: 354 RVA: 0x00006FBE File Offset: 0x000051BE
			public Task<object> Execute(object instance, object[] arguments)
			{
				return this._executor(instance, arguments);
			}

			// Token: 0x06000163 RID: 355 RVA: 0x00006FD0 File Offset: 0x000051D0
			private static Task<object> Convert<T>(object taskAsObject)
			{
				Task<T> task = (Task<T>)taskAsObject;
				return task.CastToObject<T>();
			}

			// Token: 0x06000164 RID: 356 RVA: 0x00006FEC File Offset: 0x000051EC
			[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
			private static Func<object, Task<object>> CompileGenericTaskConversionDelegate(Type taskValueType)
			{
				return (Func<object, Task<object>>)Delegate.CreateDelegate(typeof(Func<object, Task<object>>), ReflectedHttpActionDescriptor.ActionExecutor._convertOfTMethod.MakeGenericMethod(new Type[]
				{
					taskValueType
				}));
			}

			// Token: 0x06000165 RID: 357 RVA: 0x00007130 File Offset: 0x00005330
			private static Func<object, object[], Task<object>> GetExecutor(MethodInfo methodInfo)
			{
				ReflectedHttpActionDescriptor.ActionExecutor.<>c__DisplayClassd CS$<>8__locals1 = new ReflectedHttpActionDescriptor.ActionExecutor.<>c__DisplayClassd();
				CS$<>8__locals1.methodInfo = methodInfo;
				ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "instance");
				ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object[]), "parameters");
				List<Expression> list = new List<Expression>();
				ParameterInfo[] parameters = CS$<>8__locals1.methodInfo.GetParameters();
				for (int i = 0; i < parameters.Length; i++)
				{
					ParameterInfo parameterInfo = parameters[i];
					BinaryExpression expression = Expression.ArrayIndex(parameterExpression2, Expression.Constant(i));
					UnaryExpression item = Expression.Convert(expression, parameterInfo.ParameterType);
					list.Add(item);
				}
				UnaryExpression instance2 = (!CS$<>8__locals1.methodInfo.IsStatic) ? Expression.Convert(parameterExpression, CS$<>8__locals1.methodInfo.ReflectedType) : null;
				MethodCallExpression methodCallExpression = Expression.Call(instance2, CS$<>8__locals1.methodInfo, list);
				if (methodCallExpression.Type == typeof(void))
				{
					Expression<Action<object, object[]>> expression2 = Expression.Lambda<Action<object, object[]>>(methodCallExpression, new ParameterExpression[]
					{
						parameterExpression,
						parameterExpression2
					});
					Action<object, object[]> voidExecutor = expression2.Compile();
					return delegate(object instance, object[] methodParameters)
					{
						voidExecutor(instance, methodParameters);
						return TaskHelpers.NullResult();
					};
				}
				UnaryExpression body = Expression.Convert(methodCallExpression, typeof(object));
				Expression<Func<object, object[], object>> expression3 = Expression.Lambda<Func<object, object[], object>>(body, new ParameterExpression[]
				{
					parameterExpression,
					parameterExpression2
				});
				Func<object, object[], object> compiled = expression3.Compile();
				if (methodCallExpression.Type == typeof(Task))
				{
					return delegate(object instance, object[] methodParameters)
					{
						Task task = (Task)compiled(instance, methodParameters);
						ReflectedHttpActionDescriptor.ActionExecutor.ThrowIfWrappedTaskInstance(CS$<>8__locals1.methodInfo, task.GetType());
						return task.CastToObject();
					};
				}
				if (typeof(Task).IsAssignableFrom(methodCallExpression.Type))
				{
					Type taskInnerTypeOrNull = TypeHelper.GetTaskInnerTypeOrNull(methodCallExpression.Type);
					Func<object, Task<object>> compiledConversion = ReflectedHttpActionDescriptor.ActionExecutor.CompileGenericTaskConversionDelegate(taskInnerTypeOrNull);
					return delegate(object instance, object[] methodParameters)
					{
						object arg = compiled(instance, methodParameters);
						return compiledConversion(arg);
					};
				}
				return delegate(object instance, object[] methodParameters)
				{
					object obj = compiled(instance, methodParameters);
					Task task = obj as Task;
					if (task != null)
					{
						throw Error.InvalidOperation(SRResources.ActionExecutor_UnexpectedTaskInstance, new object[]
						{
							CS$<>8__locals1.methodInfo.Name,
							CS$<>8__locals1.methodInfo.DeclaringType.Name
						});
					}
					return TaskHelpers.FromResult<object>(obj);
				};
			}

			// Token: 0x06000166 RID: 358 RVA: 0x0000735C File Offset: 0x0000555C
			private static void ThrowIfWrappedTaskInstance(MethodInfo method, Type type)
			{
				if (type != typeof(Task))
				{
					Type taskInnerTypeOrNull = TypeHelper.GetTaskInnerTypeOrNull(type);
					if (taskInnerTypeOrNull != null && typeof(Task).IsAssignableFrom(taskInnerTypeOrNull))
					{
						throw Error.InvalidOperation(SRResources.ActionExecutor_WrappedTaskInstance, new object[]
						{
							method.Name,
							method.DeclaringType.Name,
							type.FullName
						});
					}
				}
			}

			// Token: 0x04000067 RID: 103
			private readonly Func<object, object[], Task<object>> _executor;

			// Token: 0x04000068 RID: 104
			private static MethodInfo _convertOfTMethod = typeof(ReflectedHttpActionDescriptor.ActionExecutor).GetMethod("Convert", BindingFlags.Static | BindingFlags.NonPublic);
		}
	}
}
