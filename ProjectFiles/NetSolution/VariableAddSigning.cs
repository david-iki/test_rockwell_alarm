#region Using directives
using System;
using System.Linq;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NetLogic;
using FTOptix.NativeUI;
using FTOptix.RAEtherNetIP;
using FTOptix.Alarm;
using FTOptix.Retentivity;
using FTOptix.CoreBase;
using FTOptix.CommunicationDriver;
using FTOptix.Core;
using FTOptix.AuditSigning;
using FTOptix.EventLogger;
using FTOptix.Store;
#endregion

public class VariableAddSigning : BaseNetLogic
{
    [ExportMethod]
    public void Method1()
    {
        var sourceVar = Project.Current.GetVariable("Model/Variable1") ?? throw new ArgumentException("Cannot find source variable");
        // Create the audit variable
        var auditVar = InformationModel.Make<AuditInfo>("AuditSigning Signature");
        sourceVar.Add(auditVar);
        
    }
// This method will add the AuditSigning signature to all variables in the AuditVar folder
    [ExportMethod]
    public void ModifyAuditVar()
    {
     
        var AuditFolder = Project.Current.Get("Model/AuditVar") ?? throw new ArgumentException("Cannot find AuditSigning folder");
        
        foreach (var variable in AuditFolder.Children)
        {   
            var auditVar = InformationModel.Make<AuditInfo>("AuditSigning Signature");
            variable.Add(auditVar);
          
        }
                
    }
}
