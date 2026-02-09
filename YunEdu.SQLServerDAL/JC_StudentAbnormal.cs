using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200002B RID: 43
	public class JC_StudentAbnormal : IJC_StudentAbnormal
	{
		// Token: 0x06000248 RID: 584 RVA: 0x000247AC File Offset: 0x000229AC
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_JC_StudentAbnormal_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00024810 File Offset: 0x00022A10
		public bool Add(JC_StudentAbnormal model)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AbnormalType", SqlDbType.NVarChar, 2),
				new SqlParameter("@AbnormalReason", SqlDbType.NVarChar, 256),
				new SqlParameter("@FromSchool", SqlDbType.Int, 4),
				new SqlParameter("@ToSchool", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@UnPassReason", SqlDbType.NVarChar, 256),
				new SqlParameter("@PassDate", SqlDbType.DateTime),
				new SqlParameter("@PassByUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromTermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromGradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ToTermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ToGradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ToClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AbnormalStartTime", SqlDbType.DateTime),
				new SqlParameter("@AbnormalEndTime", SqlDbType.DateTime),
				new SqlParameter("@ApprovalNumber", SqlDbType.NVarChar, 100),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 256),
				new SqlParameter("@ToPlace", SqlDbType.NVarChar, 256),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.UserId;
			array[2].Value = model.AbnormalType;
			array[3].Value = model.AbnormalReason;
			array[4].Value = model.FromSchool;
			array[5].Value = model.ToSchool;
			array[6].Value = model.CreateDate;
			array[7].Value = model.CreateUserId;
			array[8].Value = model.IsPassed;
			array[9].Value = model.UnPassReason;
			array[10].Value = model.PassDate;
			array[11].Value = model.PassByUserId;
			array[12].Value = model.FromTermId;
			array[13].Value = model.FromGradeId;
			array[14].Value = model.FromClassId;
			array[15].Value = model.ToTermId;
			array[16].Value = model.ToGradeId;
			array[17].Value = model.ToClassId;
			array[18].Value = model.AbnormalStartTime;
			array[19].Value = model.AbnormalEndTime;
			array[20].Value = model.ApprovalNumber;
			array[21].Value = model.Remark;
			array[22].Value = model.ToPlace;
			array[23].Value = model.SchoolYear;
			int num;
			DbHelperSQL.RunProcedure("UP_JC_StudentAbnormal_ADD", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00024BBC File Offset: 0x00022DBC
		public bool Update(JC_StudentAbnormal model)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AbnormalType", SqlDbType.NVarChar, 2),
				new SqlParameter("@AbnormalReason", SqlDbType.NVarChar, 256),
				new SqlParameter("@FromSchool", SqlDbType.Int, 4),
				new SqlParameter("@ToSchool", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@UnPassReason", SqlDbType.NVarChar, 256),
				new SqlParameter("@PassDate", SqlDbType.DateTime),
				new SqlParameter("@PassByUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromTermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromGradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FromClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ToTermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ToGradeId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ToClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AbnormalStartTime", SqlDbType.DateTime),
				new SqlParameter("@AbnormalEndTime", SqlDbType.DateTime),
				new SqlParameter("@ApprovalNumber", SqlDbType.NVarChar, 100),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 256),
				new SqlParameter("@ToPlace", SqlDbType.NVarChar, 256),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = model.Id;
			array[1].Value = model.UserId;
			array[2].Value = model.AbnormalType;
			array[3].Value = model.AbnormalReason;
			array[4].Value = model.FromSchool;
			array[5].Value = model.ToSchool;
			array[6].Value = model.CreateDate;
			array[7].Value = model.CreateUserId;
			array[8].Value = model.IsPassed;
			array[9].Value = model.UnPassReason;
			array[10].Value = model.PassDate;
			array[11].Value = model.PassByUserId;
			array[12].Value = model.FromTermId;
			array[13].Value = model.FromGradeId;
			array[14].Value = model.FromClassId;
			array[15].Value = model.ToTermId;
			array[16].Value = model.ToGradeId;
			array[17].Value = model.ToClassId;
			array[18].Value = model.AbnormalStartTime;
			array[19].Value = model.AbnormalEndTime;
			array[20].Value = model.ApprovalNumber;
			array[21].Value = model.Remark;
			array[22].Value = model.ToPlace;
			array[23].Value = model.SchoolYear;
			DbHelperSQL.RunProcedure("UP_JC_StudentAbnormal_Update", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00024F6C File Offset: 0x0002316C
		public bool Delete(Guid Id)
		{
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_JC_StudentAbnormal_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00024FCC File Offset: 0x000231CC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_StudentAbnormal ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00025028 File Offset: 0x00023228
		public JC_StudentAbnormal GetModel(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			JC_StudentAbnormal jc_StudentAbnormal = new JC_StudentAbnormal();
			DataSet dataSet = DbHelperSQL.RunProcedure("UP_JC_StudentAbnormal_GetModel", array, "ds", null);
			JC_StudentAbnormal result;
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

		// Token: 0x0600024E RID: 590 RVA: 0x000250C4 File Offset: 0x000232C4
		public JC_StudentAbnormal DataRowToModel(DataRow row)
		{
			JC_StudentAbnormal jc_StudentAbnormal = new JC_StudentAbnormal();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jc_StudentAbnormal.Id = new Guid(row["Id"].ToString());
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					jc_StudentAbnormal.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["AbnormalType"] != null)
				{
					jc_StudentAbnormal.AbnormalType = row["AbnormalType"].ToString();
				}
				if (row["AbnormalReason"] != null)
				{
					jc_StudentAbnormal.AbnormalReason = row["AbnormalReason"].ToString();
				}
				if (row["FromSchool"] != null && row["FromSchool"].ToString() != "")
				{
					jc_StudentAbnormal.FromSchool = new int?(int.Parse(row["FromSchool"].ToString()));
				}
				if (row["ToSchool"] != null && row["ToSchool"].ToString() != "")
				{
					jc_StudentAbnormal.ToSchool = new int?(int.Parse(row["ToSchool"].ToString()));
				}
				if (row["CreateDate"] != null && row["CreateDate"].ToString() != "")
				{
					jc_StudentAbnormal.CreateDate = new DateTime?(DateTime.Parse(row["CreateDate"].ToString()));
				}
				if (row["CreateUserId"] != null && row["CreateUserId"].ToString() != "")
				{
					jc_StudentAbnormal.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				if (row["IsPassed"] != null && row["IsPassed"].ToString() != "")
				{
					if (row["IsPassed"].ToString() == "1" || row["IsPassed"].ToString().ToLower() == "true")
					{
						jc_StudentAbnormal.IsPassed = true;
					}
					else
					{
						jc_StudentAbnormal.IsPassed = false;
					}
				}
				if (row["UnPassReason"] != null)
				{
					jc_StudentAbnormal.UnPassReason = row["UnPassReason"].ToString();
				}
				if (row["PassDate"] != null && row["PassDate"].ToString() != "")
				{
					jc_StudentAbnormal.PassDate = new DateTime?(DateTime.Parse(row["PassDate"].ToString()));
				}
				if (row["PassByUserId"] != null && row["PassByUserId"].ToString() != "")
				{
					jc_StudentAbnormal.PassByUserId = new Guid(row["PassByUserId"].ToString());
				}
				if (row["FromTermId"] != null && row["FromTermId"].ToString() != "")
				{
					jc_StudentAbnormal.FromTermId = new Guid(row["FromTermId"].ToString());
				}
				if (row["FromGradeId"] != null && row["FromGradeId"].ToString() != "")
				{
					jc_StudentAbnormal.FromGradeId = new Guid(row["FromGradeId"].ToString());
				}
				if (row["FromClassId"] != null && row["FromClassId"].ToString() != "")
				{
					jc_StudentAbnormal.FromClassId = new Guid(row["FromClassId"].ToString());
				}
				if (row["ToTermId"] != null && row["ToTermId"].ToString() != "")
				{
					jc_StudentAbnormal.ToTermId = new Guid(row["ToTermId"].ToString());
				}
				if (row["ToGradeId"] != null && row["ToGradeId"].ToString() != "")
				{
					jc_StudentAbnormal.ToGradeId = new Guid(row["ToGradeId"].ToString());
				}
				if (row["ToClassId"] != null && row["ToClassId"].ToString() != "")
				{
					jc_StudentAbnormal.ToClassId = new Guid(row["ToClassId"].ToString());
				}
				if (row["AbnormalStartTime"] != null && row["AbnormalStartTime"].ToString() != "")
				{
					jc_StudentAbnormal.AbnormalStartTime = new DateTime?(DateTime.Parse(row["AbnormalStartTime"].ToString()));
				}
				if (row["AbnormalEndTime"] != null && row["AbnormalEndTime"].ToString() != "")
				{
					jc_StudentAbnormal.AbnormalEndTime = new DateTime?(DateTime.Parse(row["AbnormalEndTime"].ToString()));
				}
				if (row["ApprovalNumber"] != null)
				{
					jc_StudentAbnormal.ApprovalNumber = row["ApprovalNumber"].ToString();
				}
				if (row["Remark"] != null)
				{
					jc_StudentAbnormal.Remark = row["Remark"].ToString();
				}
				if (row["ToPlace"] != null)
				{
					jc_StudentAbnormal.ToPlace = row["ToPlace"].ToString();
				}
				if (row["SchoolYear"] != null)
				{
					jc_StudentAbnormal.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return jc_StudentAbnormal;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x000257C8 File Offset: 0x000239C8
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,UserId,AbnormalType,AbnormalReason,FromSchool,ToSchool,CreateDate,CreateUserId,IsPassed,UnPassReason,PassDate,PassByUserId,FromTermId,FromGradeId,FromClassId,ToTermId,ToGradeId,ToClassId,AbnormalStartTime,AbnormalEndTime,ApprovalNumber,Remark,ToPlace,SchoolYear ");
			stringBuilder.Append(" FROM JC_StudentAbnormal ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00025830 File Offset: 0x00023A30
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,UserId,AbnormalType,AbnormalReason,FromSchool,ToSchool,CreateDate,CreateUserId,IsPassed,UnPassReason,PassDate,PassByUserId,FromTermId,FromGradeId,FromClassId,ToTermId,ToGradeId,ToClassId,AbnormalStartTime,AbnormalEndTime,ApprovalNumber,Remark,ToPlace,SchoolYear ");
			stringBuilder.Append(" FROM JC_StudentAbnormal ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x000258DC File Offset: 0x00023ADC
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_StudentAbnormal ");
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

		// Token: 0x06000252 RID: 594 RVA: 0x00025950 File Offset: 0x00023B50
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from JC_StudentAbnormal T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
