using System;
using System.Collections;
using System.Text;

namespace NPOI.SS.Formula
{
	// Token: 0x02000193 RID: 403
	public class CollaboratingWorkbooksEnvironment
	{
		// Token: 0x06000EE4 RID: 3812 RVA: 0x00027C17 File Offset: 0x00025E17
		private CollaboratingWorkbooksEnvironment()
		{
			this._evaluatorsByName = new Hashtable();
			this._evaluators = new WorkbookEvaluator[0];
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00027C38 File Offset: 0x00025E38
		public static void Setup(string[] workbookNames, WorkbookEvaluator[] evaluators)
		{
			int num = workbookNames.Length;
			if (evaluators.Length != num)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Number of workbook names is ",
					num,
					" but number of evaluators is ",
					evaluators.Length
				}));
			}
			if (num < 1)
			{
				throw new ArgumentException("Must provide at least one collaborating worbook");
			}
			new CollaboratingWorkbooksEnvironment(workbookNames, evaluators, num);
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x00027CA0 File Offset: 0x00025EA0
		private CollaboratingWorkbooksEnvironment(string[] workbookNames, WorkbookEvaluator[] evaluators, int nItems)
		{
			Hashtable hashtable = new Hashtable(nItems * 3 / 2);
			Hashtable hashtable2 = new Hashtable(nItems * 3 / 2);
			for (int i = 0; i < nItems; i++)
			{
				string text = workbookNames[i];
				WorkbookEvaluator workbookEvaluator = evaluators[i];
				if (hashtable.ContainsKey(text))
				{
					throw new ArgumentException("Duplicate workbook name '" + text + "'");
				}
				if (hashtable2.ContainsKey(workbookEvaluator))
				{
					string message = "Attempted To register same workbook under names '" + hashtable2[string.Concat(new object[]
					{
						workbookEvaluator,
						"' and '",
						text,
						"'"
					})];
					throw new ArgumentException(message);
				}
				hashtable2[workbookEvaluator] = text;
				hashtable[text] = workbookEvaluator;
			}
			this.UnhookOldEnvironments(evaluators);
			CollaboratingWorkbooksEnvironment.HookNewEnvironment(evaluators, this);
			this._unhooked = false;
			this._evaluators = evaluators;
			this._evaluatorsByName = hashtable;
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00027D88 File Offset: 0x00025F88
		private static void HookNewEnvironment(WorkbookEvaluator[] evaluators, CollaboratingWorkbooksEnvironment env)
		{
			int num = evaluators.Length;
			IEvaluationListener evaluationListener = evaluators[0].GetEvaluationListener();
			for (int i = 0; i < num; i++)
			{
				if (evaluationListener != evaluators[i].GetEvaluationListener())
				{
					throw new Exception("Workbook evaluators must all have the same evaluation listener");
				}
			}
			EvaluationCache cache = new EvaluationCache(evaluationListener);
			for (int j = 0; j < num; j++)
			{
				evaluators[j].AttachToEnvironment(env, cache, j);
			}
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x00027DE8 File Offset: 0x00025FE8
		private void UnhookOldEnvironments(WorkbookEvaluator[] evaluators)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < evaluators.Length; i++)
			{
				arrayList.Add(evaluators[i].GetEnvironment());
			}
			CollaboratingWorkbooksEnvironment[] array = new CollaboratingWorkbooksEnvironment[arrayList.Count];
			array = (CollaboratingWorkbooksEnvironment[])arrayList.ToArray(typeof(CollaboratingWorkbooksEnvironment));
			for (int j = 0; j < array.Length; j++)
			{
				array[j].Unhook();
			}
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00027E50 File Offset: 0x00026050
		private void Unhook()
		{
			if (this._evaluators.Length < 1)
			{
				return;
			}
			for (int i = 0; i < this._evaluators.Length; i++)
			{
				this._evaluators[i].DetachFromEnvironment();
			}
			this._unhooked = true;
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00027E90 File Offset: 0x00026090
		public WorkbookEvaluator GetWorkbookEvaluator(string workbookName)
		{
			if (this._unhooked)
			{
				throw new InvalidOperationException("This environment Has been unhooked");
			}
			if (this._evaluatorsByName.ContainsKey(workbookName))
			{
				return (WorkbookEvaluator)this._evaluatorsByName[workbookName];
			}
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append("Could not resolve external workbook name '").Append(workbookName).Append("'.");
			if (this._evaluators.Length < 1)
			{
				stringBuilder.Append(" Workbook environment has not been set up.");
			}
			else
			{
				stringBuilder.Append(" The following workbook names are valid: (");
				IEnumerator enumerator = this._evaluatorsByName.Keys.GetEnumerator();
				int num = 0;
				while (enumerator.MoveNext())
				{
					if (num++ > 0)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append("'").Append(enumerator.Current).Append("'");
				}
				stringBuilder.Append(")");
			}
			throw new WorkbookNotFoundException(stringBuilder.ToString());
		}

		// Token: 0x040006AD RID: 1709
		public static CollaboratingWorkbooksEnvironment EMPTY = new CollaboratingWorkbooksEnvironment();

		// Token: 0x040006AE RID: 1710
		private Hashtable _evaluatorsByName;

		// Token: 0x040006AF RID: 1711
		private WorkbookEvaluator[] _evaluators;

		// Token: 0x040006B0 RID: 1712
		private bool _unhooked;
	}
}
