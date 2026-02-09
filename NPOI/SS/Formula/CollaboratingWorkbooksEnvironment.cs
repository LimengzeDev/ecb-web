using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula
{
	// Token: 0x020003CE RID: 974
	public class CollaboratingWorkbooksEnvironment
	{
		// Token: 0x060026C2 RID: 9922 RVA: 0x0007C3E2 File Offset: 0x0007A5E2
		private CollaboratingWorkbooksEnvironment()
		{
			this._evaluatorsByName = new Dictionary<string, WorkbookEvaluator>();
			this._evaluators = new WorkbookEvaluator[0];
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x0007C404 File Offset: 0x0007A604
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
			CollaboratingWorkbooksEnvironment env = new CollaboratingWorkbooksEnvironment(workbookNames, evaluators, num);
			CollaboratingWorkbooksEnvironment.HookNewEnvironment(evaluators, env);
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x0007C474 File Offset: 0x0007A674
		public static void Setup(Dictionary<string, WorkbookEvaluator> evaluatorsByName)
		{
			if (evaluatorsByName.Count < 1)
			{
				throw new ArgumentException("Must provide at least one collaborating worbook");
			}
			List<WorkbookEvaluator> list = new List<WorkbookEvaluator>(evaluatorsByName.Count);
			list.AddRange(evaluatorsByName.Values);
			WorkbookEvaluator[] evaluators = list.ToArray();
			new CollaboratingWorkbooksEnvironment(evaluatorsByName, evaluators);
		}

		// Token: 0x060026C5 RID: 9925 RVA: 0x0007C4BC File Offset: 0x0007A6BC
		public static void SetupFormulaEvaluator(Dictionary<string, IFormulaEvaluator> evaluators)
		{
			Dictionary<string, WorkbookEvaluator> dictionary = new Dictionary<string, WorkbookEvaluator>(evaluators.Count);
			foreach (string key in evaluators.Keys)
			{
				IFormulaEvaluator formulaEvaluator = evaluators[key];
				if (!(formulaEvaluator is IWorkbookEvaluatorProvider))
				{
					throw new ArgumentException("Formula Evaluator " + formulaEvaluator + " provides no WorkbookEvaluator access");
				}
				dictionary.Add(key, ((IWorkbookEvaluatorProvider)formulaEvaluator).GetWorkbookEvaluator());
			}
			CollaboratingWorkbooksEnvironment.Setup(dictionary);
		}

		// Token: 0x060026C6 RID: 9926 RVA: 0x0007C554 File Offset: 0x0007A754
		private CollaboratingWorkbooksEnvironment(string[] workbookNames, WorkbookEvaluator[] evaluators, int nItems) : this(CollaboratingWorkbooksEnvironment.toUniqueMap(workbookNames, evaluators, nItems), evaluators)
		{
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x0007C568 File Offset: 0x0007A768
		private static Dictionary<string, WorkbookEvaluator> toUniqueMap(string[] workbookNames, WorkbookEvaluator[] evaluators, int nItems)
		{
			Dictionary<string, WorkbookEvaluator> dictionary = new Dictionary<string, WorkbookEvaluator>(nItems * 3 / 2);
			for (int i = 0; i < nItems; i++)
			{
				string text = workbookNames[i];
				WorkbookEvaluator value = evaluators[i];
				if (dictionary.ContainsKey(text))
				{
					throw new ArgumentException("Duplicate workbook name '" + text + "'");
				}
				dictionary.Add(text, value);
			}
			return dictionary;
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x0007C5BC File Offset: 0x0007A7BC
		private CollaboratingWorkbooksEnvironment(Dictionary<string, WorkbookEvaluator> evaluatorsByName, WorkbookEvaluator[] evaluators)
		{
			Dictionary<WorkbookEvaluator, string> dictionary = new Dictionary<WorkbookEvaluator, string>(evaluators.Length);
			foreach (string text in evaluatorsByName.Keys)
			{
				WorkbookEvaluator key = evaluatorsByName[text];
				if (dictionary.ContainsKey(key))
				{
					string message = string.Concat(new string[]
					{
						"Attempted to register same workbook under names '",
						dictionary[key],
						"' and '",
						text,
						"'"
					});
					throw new ArgumentException(message);
				}
				dictionary.Add(key, text);
			}
			this.UnhookOldEnvironments(evaluators);
			CollaboratingWorkbooksEnvironment.HookNewEnvironment(evaluators, this);
			this._unhooked = false;
			this._evaluators = evaluators;
			this._evaluatorsByName = evaluatorsByName;
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x0007C698 File Offset: 0x0007A898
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

		// Token: 0x060026CA RID: 9930 RVA: 0x0007C6F8 File Offset: 0x0007A8F8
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

		// Token: 0x060026CB RID: 9931 RVA: 0x0007C760 File Offset: 0x0007A960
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

		// Token: 0x060026CC RID: 9932 RVA: 0x0007C7A0 File Offset: 0x0007A9A0
		public WorkbookEvaluator GetWorkbookEvaluator(string workbookName)
		{
			if (this._unhooked)
			{
				throw new InvalidOperationException("This environment Has been unhooked");
			}
			if (this._evaluatorsByName.ContainsKey(workbookName))
			{
				return this._evaluatorsByName[workbookName];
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

		// Token: 0x040012BE RID: 4798
		public static readonly CollaboratingWorkbooksEnvironment EMPTY = new CollaboratingWorkbooksEnvironment();

		// Token: 0x040012BF RID: 4799
		private Dictionary<string, WorkbookEvaluator> _evaluatorsByName;

		// Token: 0x040012C0 RID: 4800
		private WorkbookEvaluator[] _evaluators;

		// Token: 0x040012C1 RID: 4801
		private bool _unhooked;
	}
}
