using System;

namespace log4net.Core
{
	// Token: 0x0200005B RID: 91
	public class ExceptionEvaluator : ITriggeringEventEvaluator
	{
		// Token: 0x060002EE RID: 750 RVA: 0x0000DB6D File Offset: 0x0000CB6D
		public ExceptionEvaluator()
		{
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000DB78 File Offset: 0x0000CB78
		public ExceptionEvaluator(Type exType, bool triggerOnSubClass)
		{
			if (exType == null)
			{
				throw new ArgumentNullException("exType");
			}
			this.m_type = exType;
			this.m_triggerOnSubclass = triggerOnSubClass;
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000DBB8 File Offset: 0x0000CBB8
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000DBD0 File Offset: 0x0000CBD0
		public Type ExceptionType
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000DBDC File Offset: 0x0000CBDC
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x0000DBF4 File Offset: 0x0000CBF4
		public bool TriggerOnSubclass
		{
			get
			{
				return this.m_triggerOnSubclass;
			}
			set
			{
				this.m_triggerOnSubclass = value;
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000DC00 File Offset: 0x0000CC00
		public bool IsTriggeringEvent(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			bool result;
			if (this.m_triggerOnSubclass && loggingEvent.ExceptionObject != null)
			{
				Type type = loggingEvent.ExceptionObject.GetType();
				result = (type == this.m_type || type.IsSubclassOf(this.m_type));
			}
			else
			{
				result = (!this.m_triggerOnSubclass && loggingEvent.ExceptionObject != null && loggingEvent.ExceptionObject.GetType() == this.m_type);
			}
			return result;
		}

		// Token: 0x0400016A RID: 362
		private Type m_type;

		// Token: 0x0400016B RID: 363
		private bool m_triggerOnSubclass;
	}
}
