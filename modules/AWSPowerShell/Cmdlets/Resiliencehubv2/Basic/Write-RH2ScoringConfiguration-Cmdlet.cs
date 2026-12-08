/*******************************************************************************
 *  Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
 *  Licensed under the Apache License, Version 2.0 (the "License"). You may not use
 *  this file except in compliance with the License. A copy of the License is located at
 *
 *  http://aws.amazon.com/apache2.0
 *
 *  or in the "license" file accompanying this file.
 *  This file is distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR
 *  CONDITIONS OF ANY KIND, either express or implied. See the License for the
 *  specific language governing permissions and limitations under the License.
 * *****************************************************************************
 *
 *  AWS Tools for Windows (TM) PowerShell (TM)
 *
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Automation;
using System.Text;
using Amazon.PowerShell.Common;
using Amazon.Runtime;
using System.Threading;
using Amazon.Resiliencehubv2;
using Amazon.Resiliencehubv2.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.RH2
{
    /// <summary>
    /// Sets the resilience scoring configuration for your account.
    /// </summary>
    [Cmdlet("Write", "RH2ScoringConfiguration", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.Resiliencehubv2.Model.ScoringConfiguration")]
    [AWSCmdlet("Calls the AWS Resilience Hub V2 PutScoringConfiguration API operation.", Operation = new[] {"PutScoringConfiguration"}, SelectReturnType = typeof(Amazon.Resiliencehubv2.Model.PutScoringConfigurationResponse))]
    [AWSCmdletOutput("Amazon.Resiliencehubv2.Model.ScoringConfiguration or Amazon.Resiliencehubv2.Model.PutScoringConfigurationResponse",
        "This cmdlet returns an Amazon.Resiliencehubv2.Model.ScoringConfiguration object.",
        "The service call response (type Amazon.Resiliencehubv2.Model.PutScoringConfigurationResponse) can be returned by specifying '-Select *'."
    )]
    public partial class WriteRH2ScoringConfigurationCmdlet : AmazonResiliencehubv2ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter ScoreThresholds_Fair
        /// <summary>
        /// <para>
        /// <para>The lowest score, from 0 to 100, in the FAIR band.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? ScoreThresholds_Fair { get; set; }
        #endregion
        
        #region Parameter ScoreThresholds_Good
        /// <summary>
        /// <para>
        /// <para>The lowest score, from 0 to 100, in the GOOD band.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? ScoreThresholds_Good { get; set; }
        #endregion
        
        #region Parameter Signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDay
        /// <summary>
        /// <para>
        /// <para>The target average number of days to resolve a finding, from 1 to 90.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDays")]
        public System.Int32? Signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDay { get; set; }
        #endregion
        
        #region Parameter Scope
        /// <summary>
        /// <para>
        /// <para>The scope of the scoring configuration.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.Resiliencehubv2.ScoringConfigurationScope")]
        public Amazon.Resiliencehubv2.ScoringConfigurationScope Scope { get; set; }
        #endregion
        
        #region Parameter Signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDay
        /// <summary>
        /// <para>
        /// <para>The number of days after which the latest assessment counts as stale, from 1 to 90.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDays")]
        public System.Int32? Signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDay { get; set; }
        #endregion
        
        #region Parameter Signals_FailureModeAssessment_FailureModeAssessmentRecency_Status
        /// <summary>
        /// <para>
        /// <para>The enablement status of the signal.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Resiliencehubv2.EnablementStatus")]
        public Amazon.Resiliencehubv2.EnablementStatus Signals_FailureModeAssessment_FailureModeAssessmentRecency_Status { get; set; }
        #endregion
        
        #region Parameter Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Status
        /// <summary>
        /// <para>
        /// <para>The enablement status of the signal.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Resiliencehubv2.EnablementStatus")]
        public Amazon.Resiliencehubv2.EnablementStatus Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Status { get; set; }
        #endregion
        
        #region Parameter Signals_FailureModeAssessment_FailureModeFindingSeverity_Status
        /// <summary>
        /// <para>
        /// <para>The enablement status of the signal.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Resiliencehubv2.EnablementStatus")]
        public Amazon.Resiliencehubv2.EnablementStatus Signals_FailureModeAssessment_FailureModeFindingSeverity_Status { get; set; }
        #endregion
        
        #region Parameter Signals_FailureModeAssessment_PolicyAchievability_Status
        /// <summary>
        /// <para>
        /// <para>The enablement status of the signal.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Resiliencehubv2.EnablementStatus")]
        public Amazon.Resiliencehubv2.EnablementStatus Signals_FailureModeAssessment_PolicyAchievability_Status { get; set; }
        #endregion
        
        #region Parameter Signals_ResilienceTesting_TestRunSuccessRate_Status
        /// <summary>
        /// <para>
        /// <para>The enablement status of the signal.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.Resiliencehubv2.EnablementStatus")]
        public Amazon.Resiliencehubv2.EnablementStatus Signals_ResilienceTesting_TestRunSuccessRate_Status { get; set; }
        #endregion
        
        #region Parameter Status
        /// <summary>
        /// <para>
        /// <para>The enablement status of scoring for your account.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.Resiliencehubv2.EnablementStatus")]
        public Amazon.Resiliencehubv2.EnablementStatus Status { get; set; }
        #endregion
        
        #region Parameter Signals_FailureModeAssessment_FailureModeAssessmentRecency_Weight
        /// <summary>
        /// <para>
        /// <para>The weight of the signal in the resilience score.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Signals_FailureModeAssessment_FailureModeAssessmentRecency_Weight { get; set; }
        #endregion
        
        #region Parameter Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Weight
        /// <summary>
        /// <para>
        /// <para>The weight of the signal in the resilience score.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Weight { get; set; }
        #endregion
        
        #region Parameter Signals_FailureModeAssessment_FailureModeFindingSeverity_Weight
        /// <summary>
        /// <para>
        /// <para>The weight of the signal in the resilience score.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Signals_FailureModeAssessment_FailureModeFindingSeverity_Weight { get; set; }
        #endregion
        
        #region Parameter Signals_FailureModeAssessment_PolicyAchievability_Weight
        /// <summary>
        /// <para>
        /// <para>The weight of the signal in the resilience score.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Signals_FailureModeAssessment_PolicyAchievability_Weight { get; set; }
        #endregion
        
        #region Parameter Signals_ResilienceTesting_TestRunSuccessRate_Weight
        /// <summary>
        /// <para>
        /// <para>The weight of the signal in the resilience score.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? Signals_ResilienceTesting_TestRunSuccessRate_Weight { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'ScoringConfiguration'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.Resiliencehubv2.Model.PutScoringConfigurationResponse).
        /// Specifying the name of a property of type Amazon.Resiliencehubv2.Model.PutScoringConfigurationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "ScoringConfiguration";
        #endregion
        
        #region Parameter Force
        /// <summary>
        /// This parameter overrides confirmation prompts to force 
        /// the cmdlet to continue its operation. This parameter should always
        /// be used with caution.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public SwitchParameter Force { get; set; }
        #endregion
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var resourceIdentifiersText = string.Empty;
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-RH2ScoringConfiguration (PutScoringConfiguration)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.Resiliencehubv2.Model.PutScoringConfigurationResponse, WriteRH2ScoringConfigurationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.Scope = this.Scope;
            #if MODULAR
            if (this.Scope == null && ParameterWasBound(nameof(this.Scope)))
            {
                WriteWarning("You are passing $null as a value for parameter Scope which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ScoreThresholds_Fair = this.ScoreThresholds_Fair;
            context.ScoreThresholds_Good = this.ScoreThresholds_Good;
            context.Signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDay = this.Signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDay;
            context.Signals_FailureModeAssessment_FailureModeAssessmentRecency_Status = this.Signals_FailureModeAssessment_FailureModeAssessmentRecency_Status;
            context.Signals_FailureModeAssessment_FailureModeAssessmentRecency_Weight = this.Signals_FailureModeAssessment_FailureModeAssessmentRecency_Weight;
            context.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDay = this.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDay;
            context.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Status = this.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Status;
            context.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Weight = this.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Weight;
            context.Signals_FailureModeAssessment_FailureModeFindingSeverity_Status = this.Signals_FailureModeAssessment_FailureModeFindingSeverity_Status;
            context.Signals_FailureModeAssessment_FailureModeFindingSeverity_Weight = this.Signals_FailureModeAssessment_FailureModeFindingSeverity_Weight;
            context.Signals_FailureModeAssessment_PolicyAchievability_Status = this.Signals_FailureModeAssessment_PolicyAchievability_Status;
            context.Signals_FailureModeAssessment_PolicyAchievability_Weight = this.Signals_FailureModeAssessment_PolicyAchievability_Weight;
            context.Signals_ResilienceTesting_TestRunSuccessRate_Status = this.Signals_ResilienceTesting_TestRunSuccessRate_Status;
            context.Signals_ResilienceTesting_TestRunSuccessRate_Weight = this.Signals_ResilienceTesting_TestRunSuccessRate_Weight;
            context.Status = this.Status;
            #if MODULAR
            if (this.Status == null && ParameterWasBound(nameof(this.Status)))
            {
                WriteWarning("You are passing $null as a value for parameter Status which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            
            // allow further manipulation of loaded context prior to processing
            PostExecutionContextLoad(context);
            
            var output = Execute(context) as CmdletOutput;
            ProcessOutput(output);
        }
        
        #region IExecutor Members
        
        public object Execute(ExecutorContext context)
        {
            var cmdletContext = context as CmdletContext;
            // create request
            var request = new Amazon.Resiliencehubv2.Model.PutScoringConfigurationRequest();
            
            if (cmdletContext.Scope != null)
            {
                request.Scope = cmdletContext.Scope;
            }
            
             // populate ScoreThresholds
            var requestScoreThresholdsIsNull = true;
            request.ScoreThresholds = new Amazon.Resiliencehubv2.Model.ScoreThresholds();
            System.Int32? requestScoreThresholds_scoreThresholds_Fair = null;
            if (cmdletContext.ScoreThresholds_Fair != null)
            {
                requestScoreThresholds_scoreThresholds_Fair = cmdletContext.ScoreThresholds_Fair.Value;
            }
            if (requestScoreThresholds_scoreThresholds_Fair != null)
            {
                request.ScoreThresholds.Fair = requestScoreThresholds_scoreThresholds_Fair.Value;
                requestScoreThresholdsIsNull = false;
            }
            System.Int32? requestScoreThresholds_scoreThresholds_Good = null;
            if (cmdletContext.ScoreThresholds_Good != null)
            {
                requestScoreThresholds_scoreThresholds_Good = cmdletContext.ScoreThresholds_Good.Value;
            }
            if (requestScoreThresholds_scoreThresholds_Good != null)
            {
                request.ScoreThresholds.Good = requestScoreThresholds_scoreThresholds_Good.Value;
                requestScoreThresholdsIsNull = false;
            }
             // determine if request.ScoreThresholds should be set to null
            if (requestScoreThresholdsIsNull)
            {
                request.ScoreThresholds = null;
            }
            
             // populate Signals
            var requestSignalsIsNull = true;
            request.Signals = new Amazon.Resiliencehubv2.Model.ScoringSignals();
            Amazon.Resiliencehubv2.Model.ResilienceTestingSignals requestSignals_signals_ResilienceTesting = null;
            
             // populate ResilienceTesting
            var requestSignals_signals_ResilienceTestingIsNull = true;
            requestSignals_signals_ResilienceTesting = new Amazon.Resiliencehubv2.Model.ResilienceTestingSignals();
            Amazon.Resiliencehubv2.Model.TestRunSuccessRateSignal requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate = null;
            
             // populate TestRunSuccessRate
            var requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRateIsNull = true;
            requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate = new Amazon.Resiliencehubv2.Model.TestRunSuccessRateSignal();
            Amazon.Resiliencehubv2.EnablementStatus requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate_signals_ResilienceTesting_TestRunSuccessRate_Status = null;
            if (cmdletContext.Signals_ResilienceTesting_TestRunSuccessRate_Status != null)
            {
                requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate_signals_ResilienceTesting_TestRunSuccessRate_Status = cmdletContext.Signals_ResilienceTesting_TestRunSuccessRate_Status;
            }
            if (requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate_signals_ResilienceTesting_TestRunSuccessRate_Status != null)
            {
                requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate.Status = requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate_signals_ResilienceTesting_TestRunSuccessRate_Status;
                requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRateIsNull = false;
            }
            System.Int32? requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate_signals_ResilienceTesting_TestRunSuccessRate_Weight = null;
            if (cmdletContext.Signals_ResilienceTesting_TestRunSuccessRate_Weight != null)
            {
                requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate_signals_ResilienceTesting_TestRunSuccessRate_Weight = cmdletContext.Signals_ResilienceTesting_TestRunSuccessRate_Weight.Value;
            }
            if (requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate_signals_ResilienceTesting_TestRunSuccessRate_Weight != null)
            {
                requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate.Weight = requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate_signals_ResilienceTesting_TestRunSuccessRate_Weight.Value;
                requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRateIsNull = false;
            }
             // determine if requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate should be set to null
            if (requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRateIsNull)
            {
                requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate = null;
            }
            if (requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate != null)
            {
                requestSignals_signals_ResilienceTesting.TestRunSuccessRate = requestSignals_signals_ResilienceTesting_signals_ResilienceTesting_TestRunSuccessRate;
                requestSignals_signals_ResilienceTestingIsNull = false;
            }
             // determine if requestSignals_signals_ResilienceTesting should be set to null
            if (requestSignals_signals_ResilienceTestingIsNull)
            {
                requestSignals_signals_ResilienceTesting = null;
            }
            if (requestSignals_signals_ResilienceTesting != null)
            {
                request.Signals.ResilienceTesting = requestSignals_signals_ResilienceTesting;
                requestSignalsIsNull = false;
            }
            Amazon.Resiliencehubv2.Model.FailureModeAssessmentSignals requestSignals_signals_FailureModeAssessment = null;
            
             // populate FailureModeAssessment
            var requestSignals_signals_FailureModeAssessmentIsNull = true;
            requestSignals_signals_FailureModeAssessment = new Amazon.Resiliencehubv2.Model.FailureModeAssessmentSignals();
            Amazon.Resiliencehubv2.Model.FailureModeFindingSeveritySignal requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity = null;
            
             // populate FailureModeFindingSeverity
            var requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverityIsNull = true;
            requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity = new Amazon.Resiliencehubv2.Model.FailureModeFindingSeveritySignal();
            Amazon.Resiliencehubv2.EnablementStatus requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity_signals_FailureModeAssessment_FailureModeFindingSeverity_Status = null;
            if (cmdletContext.Signals_FailureModeAssessment_FailureModeFindingSeverity_Status != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity_signals_FailureModeAssessment_FailureModeFindingSeverity_Status = cmdletContext.Signals_FailureModeAssessment_FailureModeFindingSeverity_Status;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity_signals_FailureModeAssessment_FailureModeFindingSeverity_Status != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity.Status = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity_signals_FailureModeAssessment_FailureModeFindingSeverity_Status;
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverityIsNull = false;
            }
            System.Int32? requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity_signals_FailureModeAssessment_FailureModeFindingSeverity_Weight = null;
            if (cmdletContext.Signals_FailureModeAssessment_FailureModeFindingSeverity_Weight != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity_signals_FailureModeAssessment_FailureModeFindingSeverity_Weight = cmdletContext.Signals_FailureModeAssessment_FailureModeFindingSeverity_Weight.Value;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity_signals_FailureModeAssessment_FailureModeFindingSeverity_Weight != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity.Weight = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity_signals_FailureModeAssessment_FailureModeFindingSeverity_Weight.Value;
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverityIsNull = false;
            }
             // determine if requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity should be set to null
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverityIsNull)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity = null;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity != null)
            {
                requestSignals_signals_FailureModeAssessment.FailureModeFindingSeverity = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingSeverity;
                requestSignals_signals_FailureModeAssessmentIsNull = false;
            }
            Amazon.Resiliencehubv2.Model.PolicyAchievabilitySignal requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability = null;
            
             // populate PolicyAchievability
            var requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievabilityIsNull = true;
            requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability = new Amazon.Resiliencehubv2.Model.PolicyAchievabilitySignal();
            Amazon.Resiliencehubv2.EnablementStatus requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability_signals_FailureModeAssessment_PolicyAchievability_Status = null;
            if (cmdletContext.Signals_FailureModeAssessment_PolicyAchievability_Status != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability_signals_FailureModeAssessment_PolicyAchievability_Status = cmdletContext.Signals_FailureModeAssessment_PolicyAchievability_Status;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability_signals_FailureModeAssessment_PolicyAchievability_Status != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability.Status = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability_signals_FailureModeAssessment_PolicyAchievability_Status;
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievabilityIsNull = false;
            }
            System.Int32? requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability_signals_FailureModeAssessment_PolicyAchievability_Weight = null;
            if (cmdletContext.Signals_FailureModeAssessment_PolicyAchievability_Weight != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability_signals_FailureModeAssessment_PolicyAchievability_Weight = cmdletContext.Signals_FailureModeAssessment_PolicyAchievability_Weight.Value;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability_signals_FailureModeAssessment_PolicyAchievability_Weight != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability.Weight = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability_signals_FailureModeAssessment_PolicyAchievability_Weight.Value;
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievabilityIsNull = false;
            }
             // determine if requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability should be set to null
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievabilityIsNull)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability = null;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability != null)
            {
                requestSignals_signals_FailureModeAssessment.PolicyAchievability = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_PolicyAchievability;
                requestSignals_signals_FailureModeAssessmentIsNull = false;
            }
            Amazon.Resiliencehubv2.Model.FailureModeAssessmentRecencySignal requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency = null;
            
             // populate FailureModeAssessmentRecency
            var requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecencyIsNull = true;
            requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency = new Amazon.Resiliencehubv2.Model.FailureModeAssessmentRecencySignal();
            System.Int32? requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDay = null;
            if (cmdletContext.Signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDay != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDay = cmdletContext.Signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDay.Value;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDay != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency.StalenessThresholdDays = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDay.Value;
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecencyIsNull = false;
            }
            Amazon.Resiliencehubv2.EnablementStatus requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_Status = null;
            if (cmdletContext.Signals_FailureModeAssessment_FailureModeAssessmentRecency_Status != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_Status = cmdletContext.Signals_FailureModeAssessment_FailureModeAssessmentRecency_Status;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_Status != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency.Status = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_Status;
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecencyIsNull = false;
            }
            System.Int32? requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_Weight = null;
            if (cmdletContext.Signals_FailureModeAssessment_FailureModeAssessmentRecency_Weight != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_Weight = cmdletContext.Signals_FailureModeAssessment_FailureModeAssessmentRecency_Weight.Value;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_Weight != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency.Weight = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency_signals_FailureModeAssessment_FailureModeAssessmentRecency_Weight.Value;
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecencyIsNull = false;
            }
             // determine if requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency should be set to null
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecencyIsNull)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency = null;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency != null)
            {
                requestSignals_signals_FailureModeAssessment.FailureModeAssessmentRecency = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeAssessmentRecency;
                requestSignals_signals_FailureModeAssessmentIsNull = false;
            }
            Amazon.Resiliencehubv2.Model.FailureModeFindingResolutionRateSignal requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate = null;
            
             // populate FailureModeFindingResolutionRate
            var requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRateIsNull = true;
            requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate = new Amazon.Resiliencehubv2.Model.FailureModeFindingResolutionRateSignal();
            System.Int32? requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDay = null;
            if (cmdletContext.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDay != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDay = cmdletContext.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDay.Value;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDay != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate.ResolutionTargetDays = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDay.Value;
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRateIsNull = false;
            }
            Amazon.Resiliencehubv2.EnablementStatus requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_Status = null;
            if (cmdletContext.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Status != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_Status = cmdletContext.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Status;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_Status != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate.Status = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_Status;
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRateIsNull = false;
            }
            System.Int32? requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_Weight = null;
            if (cmdletContext.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Weight != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_Weight = cmdletContext.Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Weight.Value;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_Weight != null)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate.Weight = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate_signals_FailureModeAssessment_FailureModeFindingResolutionRate_Weight.Value;
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRateIsNull = false;
            }
             // determine if requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate should be set to null
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRateIsNull)
            {
                requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate = null;
            }
            if (requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate != null)
            {
                requestSignals_signals_FailureModeAssessment.FailureModeFindingResolutionRate = requestSignals_signals_FailureModeAssessment_signals_FailureModeAssessment_FailureModeFindingResolutionRate;
                requestSignals_signals_FailureModeAssessmentIsNull = false;
            }
             // determine if requestSignals_signals_FailureModeAssessment should be set to null
            if (requestSignals_signals_FailureModeAssessmentIsNull)
            {
                requestSignals_signals_FailureModeAssessment = null;
            }
            if (requestSignals_signals_FailureModeAssessment != null)
            {
                request.Signals.FailureModeAssessment = requestSignals_signals_FailureModeAssessment;
                requestSignalsIsNull = false;
            }
             // determine if request.Signals should be set to null
            if (requestSignalsIsNull)
            {
                request.Signals = null;
            }
            if (cmdletContext.Status != null)
            {
                request.Status = cmdletContext.Status;
            }
            
            CmdletOutput output;
            
            // issue call
            var client = Client ?? CreateClient(_CurrentCredentials, _RegionEndpoint);
            try
            {
                var response = CallAWSServiceOperation(client, request);
                object pipelineOutput = null;
                pipelineOutput = cmdletContext.Select(response, this);
                output = new CmdletOutput
                {
                    PipelineOutput = pipelineOutput,
                    ServiceResponse = response
                };
            }
            catch (Exception e)
            {
                output = new CmdletOutput { ErrorResponse = e };
            }
            
            return output;
        }
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.Resiliencehubv2.Model.PutScoringConfigurationResponse CallAWSServiceOperation(IAmazonResiliencehubv2 client, Amazon.Resiliencehubv2.Model.PutScoringConfigurationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS Resilience Hub V2", "PutScoringConfiguration");
            try
            {
                return client.PutScoringConfigurationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
            }
            catch (AmazonServiceException exc)
            {
                var webException = exc.InnerException as System.Net.WebException;
                if (webException != null)
                {
                    throw new Exception(Utils.Common.FormatNameResolutionFailureMessage(client.Config, webException.Message), webException);
                }
                throw;
            }
        }
        
        #endregion
        
        internal partial class CmdletContext : ExecutorContext
        {
            public Amazon.Resiliencehubv2.ScoringConfigurationScope Scope { get; set; }
            public System.Int32? ScoreThresholds_Fair { get; set; }
            public System.Int32? ScoreThresholds_Good { get; set; }
            public System.Int32? Signals_FailureModeAssessment_FailureModeAssessmentRecency_StalenessThresholdDay { get; set; }
            public Amazon.Resiliencehubv2.EnablementStatus Signals_FailureModeAssessment_FailureModeAssessmentRecency_Status { get; set; }
            public System.Int32? Signals_FailureModeAssessment_FailureModeAssessmentRecency_Weight { get; set; }
            public System.Int32? Signals_FailureModeAssessment_FailureModeFindingResolutionRate_ResolutionTargetDay { get; set; }
            public Amazon.Resiliencehubv2.EnablementStatus Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Status { get; set; }
            public System.Int32? Signals_FailureModeAssessment_FailureModeFindingResolutionRate_Weight { get; set; }
            public Amazon.Resiliencehubv2.EnablementStatus Signals_FailureModeAssessment_FailureModeFindingSeverity_Status { get; set; }
            public System.Int32? Signals_FailureModeAssessment_FailureModeFindingSeverity_Weight { get; set; }
            public Amazon.Resiliencehubv2.EnablementStatus Signals_FailureModeAssessment_PolicyAchievability_Status { get; set; }
            public System.Int32? Signals_FailureModeAssessment_PolicyAchievability_Weight { get; set; }
            public Amazon.Resiliencehubv2.EnablementStatus Signals_ResilienceTesting_TestRunSuccessRate_Status { get; set; }
            public System.Int32? Signals_ResilienceTesting_TestRunSuccessRate_Weight { get; set; }
            public Amazon.Resiliencehubv2.EnablementStatus Status { get; set; }
            public System.Func<Amazon.Resiliencehubv2.Model.PutScoringConfigurationResponse, WriteRH2ScoringConfigurationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.ScoringConfiguration;
        }
        
    }
}
