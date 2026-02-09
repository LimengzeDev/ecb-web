using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x02000032 RID: 50
	public class JC_Students_Exchanges : IJC_Students_Exchanges
	{
		// Token: 0x060002A9 RID: 681 RVA: 0x0002CEE0 File Offset: 0x0002B0E0
		public int GetMaxId()
		{
			return DbHelperSQL.GetMaxID("ExChangeId", "JC_Students_Exchanges");
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0002CF04 File Offset: 0x0002B104
		public bool Exists(int ExChangeId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExChangeId", SqlDbType.Int, 4)
			};
			array[0].Value = ExChangeId;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_Students_Exchanges_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0002CF64 File Offset: 0x0002B164
		public int Add(JC_Students_Exchanges model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExChangeId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ExChangeDate", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NewColumnId", SqlDbType.Int, 4),
				new SqlParameter("@NewColumnPath", SqlDbType.VarChar, 100),
				new SqlParameter("@DoChangeUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsConfirm", SqlDbType.Bit, 1),
				new SqlParameter("@Comment", SqlDbType.NVarChar, -1),
				new SqlParameter("@ConfirmDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Direction = ParameterDirection.Output;
			array[1].Value = model.UserId;
			array[2].Value = model.ExChangeDate;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			array[7].Value = model.NewColumnId;
			array[8].Value = model.NewColumnPath;
			array[9].Value = model.DoChangeUserId;
			array[10].Value = model.IsConfirm;
			array[11].Value = model.Comment;
			array[12].Value = model.ConfirmDate;
			array[13].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_Students_Exchanges_ADD", array, out num, null);
			return (int)array[0].Value;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0002D180 File Offset: 0x0002B380
		public bool Update(JC_Students_Exchanges model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExChangeId", SqlDbType.Int, 4),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ExChangeDate", SqlDbType.DateTime),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.VarChar, 100),
				new SqlParameter("@GradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@NewColumnId", SqlDbType.Int, 4),
				new SqlParameter("@NewColumnPath", SqlDbType.VarChar, 100),
				new SqlParameter("@DoChangeUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsConfirm", SqlDbType.Bit, 1),
				new SqlParameter("@Comment", SqlDbType.NVarChar, -1),
				new SqlParameter("@ConfirmDate", SqlDbType.DateTime),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.ExChangeId;
			array[1].Value = model.UserId;
			array[2].Value = model.ExChangeDate;
			array[3].Value = model.ColumnId;
			array[4].Value = model.ColumnPath;
			array[5].Value = model.GradeId;
			array[6].Value = model.ClassId;
			array[7].Value = model.NewColumnId;
			array[8].Value = model.NewColumnPath;
			array[9].Value = model.DoChangeUserId;
			array[10].Value = model.IsConfirm;
			array[11].Value = model.Comment;
			array[12].Value = model.ConfirmDate;
			array[13].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_Students_Exchanges_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0002D3B0 File Offset: 0x0002B5B0
		public bool Delete(int ExChangeId)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExChangeId", SqlDbType.Int, 4)
			};
			array[0].Value = ExChangeId;
			DbHelperSQL.RunProcedure("UP_JC_Students_Exchanges_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0002D410 File Offset: 0x0002B610
		public bool DeleteList(string ExChangeIdlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_Students_Exchanges ");
			stringBuilder.Append(" where ExChangeId in (" + ExChangeIdlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0002D46C File Offset: 0x0002B66C
		public JC_Students_Exchanges GetModel(int ExChangeId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ExChangeId", SqlDbType.Int, 4)
			};
			array[0].Value = ExChangeId;
			JC_Students_Exchanges jc_Students_Exchanges = new JC_Students_Exchanges();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_Students_Exchanges_GetModel", array, "ds", null);
			JC_Students_Exchanges result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0002D508 File Offset: 0x0002B708
		public JC_Students_Exchanges DataRowToModel(DataRow row)
		{
			JC_Students_Exchanges jc_Students_Exchanges = new JC_Students_Exchanges();
			if (row != null)
			{
				if (row["ExChangeId"] != null && row["ExChangeId"].ToString() != "")
				{
					jc_Students_Exchanges.ExChangeId = int.Parse(row["ExChangeId"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jc_Students_Exchanges.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["ExChangeDate"] != null && row["ExChangeDate"].ToString() != "")
				{
					jc_Students_Exchanges.ExChangeDate = new DateTime?(DateTime.Parse(row["ExChangeDate"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_Students_Exchanges.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					jc_Students_Exchanges.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["GradeId"] != null && row["GradeId"].ToString() != "")
				{
					jc_Students_Exchanges.GradeId = new Guid(row["GradeId"].ToString());
				}
				if (row["ClassId"] != null && row["ClassId"].ToString() != "")
				{
					jc_Students_Exchanges.ClassId = new Guid(row["ClassId"].ToString());
				}
				if (row["NewColumnId"] != null && row["NewColumnId"].ToString() != "")
				{
					jc_Students_Exchanges.NewColumnId = new int?(int.Parse(row["NewColumnId"].ToString()));
				}
				if (row["NewColumnPath"] != null)
				{
					jc_Students_Exchanges.NewColumnPath = row["NewColumnPath"].ToString();
				}
				if (row["DoChangeUserId"] != null && row["DoChangeUserId"].ToString() != "")
				{
					jc_Students_Exchanges.DoChangeUserId = new Guid(row["DoChangeUserId"].ToString());
				}
				if (row["IsConfirm"] != null && row["IsConfirm"].ToString() != "")
				{
					if (row["IsConfirm"].ToString() == "1" || row["IsConfirm"].ToString().ToLower() == "true")
					{
						jc_Students_Exchanges.IsConfirm = true;
					}
					else
					{
						jc_Students_Exchanges.IsConfirm = false;
					}
				}
				if (row["Comment"] != null)
				{
					jc_Students_Exchanges.Comment = row["Comment"].ToString();
				}
				if (row["ConfirmDate"] != null && row["ConfirmDate"].ToString() != "")
				{
					jc_Students_Exchanges.ConfirmDate = new DateTime?(DateTime.Parse(row["ConfirmDate"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					jc_Students_Exchanges.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_Students_Exchanges;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0002D950 File Offset: 0x0002BB50
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ExChangeId,UserId,ExChangeDate,ColumnId,ColumnPath,GradeId,ClassId,NewColumnId,NewColumnPath,DoChangeUserId,IsConfirm,Comment,ConfirmDate,SchoolYear ");
			stringBuilder.Append(" FROM JC_Students_Exchanges ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0002D9B8 File Offset: 0x0002BBB8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ExChangeId,UserId,ExChangeDate,ColumnId,ColumnPath,GradeId,ClassId,NewColumnId,NewColumnPath,DoChangeUserId,IsConfirm,Comment,ConfirmDate,SchoolYear ");
			stringBuilder.Append(" FROM JC_Students_Exchanges ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0002DA64 File Offset: 0x0002BC64
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_Students_Exchanges ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0002DAD8 File Offset: 0x0002BCD8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ExChangeId desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_Students_Exchanges T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0002DB9C File Offset: 0x0002BD9C
		public bool TransferStudent(int columnid, Guid studentid, Guid gradeId, Guid classId)
		{
			int num = 0;
			SqlParameter[] parameters = new SqlParameter[]
			{
				new SqlParameter("@StudentId", studentid),
				new SqlParameter("@columnid", columnid),
				new SqlParameter("@gradeId", gradeId),
				new SqlParameter("@classId", classId)
			};
			DbHelperSQL.RunProcedure("UP_JC_TransferStudent", parameters, out num, null);
			return num > 0;
		}
	}
}
