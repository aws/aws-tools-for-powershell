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
using Amazon.SimpleEmailV2;
using Amazon.SimpleEmailV2.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.SES2
{
    /// <summary>
    /// Lists the contacts present in a specific contact list.<br/><br/>This cmdlet automatically pages all available results to the pipeline - parameters related to iteration are only needed if you want to manually control the paginated output. To disable autopagination, use -NoAutoIteration.
    /// </summary>
    [Cmdlet("Get", "SES2ContactCollection")]
    [OutputType("Amazon.SimpleEmailV2.Model.Contact")]
    [AWSCmdlet("Calls the Amazon Simple Email Service ListContacts API operation.", Operation = new[] {"ListContacts"}, SelectReturnType = typeof(Amazon.SimpleEmailV2.Model.ListContactsResponse))]
    [AWSCmdletOutput("Amazon.SimpleEmailV2.Model.Contact or Amazon.SimpleEmailV2.Model.ListContactsResponse",
        "This cmdlet returns a collection of Amazon.SimpleEmailV2.Model.Contact objects.",
        "The service call response (type Amazon.SimpleEmailV2.Model.ListContactsResponse) can be returned by specifying '-Select *'."
    )]
    public partial class GetSES2ContactCollectionCmdlet : AmazonSimpleEmailServiceV2ClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AttributesToGet
        /// <summary>
        /// <para>
        /// <para>The names of the contact attributes to return in the <c>AttributesData</c> of each
        /// contact. You can specify up to 20 names. You can use this parameter with any filter,
        /// or with no filter. If you don't specify this parameter, or if you specify an empty
        /// list, <c>ListContacts</c> doesn't return attribute data.</para><para>To return every attribute in the contact attributes schema of the contact list, specify
        /// <c>*</c> as the only name in the list. If the list contains <c>*</c> and any other
        /// name, Amazon SES API v2 rejects the request with a <c>BadRequestException</c>.</para><para>If the contact list has a contact attributes schema, each name other than <c>*</c>
        /// must be an attribute in the schema. Otherwise, Amazon SES API v2 rejects the request
        /// with a <c>BadRequestException</c>.</para><para>If the contact list has no schema, each name other than <c>*</c> must still be a valid
        /// attribute path, or Amazon SES API v2 rejects the request with a <c>BadRequestException</c>.
        /// A period (.) separates nesting levels, so <c>address.city</c> names the <c>city</c>
        /// value inside <c>address</c>, never a key that contains a period. A name can have at
        /// most 5 levels, and a level can't be empty, contain <c>[</c>, <c>]</c>, or <c>\</c>,
        /// or have whitespace at its start or end. Amazon SES API v2 returns the value at each
        /// listed path, nested the same way in <c>AttributesData</c>, and <c>*</c> returns every
        /// top-level key of each contact. A stored key that itself contains a period can be returned
        /// only with <c>*</c>.</para><para>A request that specifies one or more names also requires permission for <c>ses:GetContact</c>
        /// on the contact list, in addition to <c>ses:ListContacts</c>. Without that permission,
        /// the request fails with an <c>AccessDeniedException</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] AttributesToGet { get; set; }
        #endregion
        
        #region Parameter ContactListName
        /// <summary>
        /// <para>
        /// <para>The name of the contact list.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true)]
        #else
        [System.Management.Automation.Parameter(Position = 0, ValueFromPipelineByPropertyName = true, ValueFromPipeline = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String ContactListName { get; set; }
        #endregion
        
        #region Parameter Filter_FilteredStatus
        /// <summary>
        /// <para>
        /// <para>The status by which you are filtering: <c>OPT_IN</c> or <c>OPT_OUT</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.SubscriptionStatus")]
        public Amazon.SimpleEmailV2.SubscriptionStatus Filter_FilteredStatus { get; set; }
        #endregion
        
        #region Parameter Filter_AttributeFilter_FilterGroup
        /// <summary>
        /// <para>
        /// <para>The filter groups of the filter. You can specify from 1 to 5 filter groups.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filter_AttributeFilter_FilterGroups")]
        public Amazon.SimpleEmailV2.Model.ContactAttributeFilterGroup[] Filter_AttributeFilter_FilterGroup { get; set; }
        #endregion
        
        #region Parameter Filter_AttributeFilter_LogicalOperator
        /// <summary>
        /// <para>
        /// <para>The operator that combines the filter groups. If the value is <c>AND</c>, a contact
        /// must match every filter group. If the value is <c>OR</c>, a contact must match at
        /// least one filter group.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.SimpleEmailV2.ContactAttributeLogicalOperator")]
        public Amazon.SimpleEmailV2.ContactAttributeLogicalOperator Filter_AttributeFilter_LogicalOperator { get; set; }
        #endregion
        
        #region Parameter TopicFilter_TopicName
        /// <summary>
        /// <para>
        /// <para>The name of a topic on which you wish to apply the filter.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filter_TopicFilter_TopicName")]
        public System.String TopicFilter_TopicName { get; set; }
        #endregion
        
        #region Parameter TopicFilter_UseDefaultIfPreferenceUnavailable
        /// <summary>
        /// <para>
        /// <para>Notes that the default subscription status should be applied to a contact because
        /// the contact has not noted their preference for subscribing to a topic.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Filter_TopicFilter_UseDefaultIfPreferenceUnavailable")]
        public System.Boolean? TopicFilter_UseDefaultIfPreferenceUnavailable { get; set; }
        #endregion
        
        #region Parameter NextToken
        /// <summary>
        /// <para>
        /// <para>A string token indicating that there might be additional contacts available to be
        /// listed. Use the token provided in the Response to use in the subsequent call to ListContacts
        /// with the same parameters to retrieve the next page of contacts.</para>
        /// </para>
        /// <para>
        /// <br/><b>Note:</b> This parameter is only used if you are manually controlling output pagination of the service API call.
        /// <br/>'NextToken' is only returned by the cmdlet when '-Select *' is specified. In order to manually control output pagination, set '-NextToken' to null for the first call then set the 'NextToken' using the same property output from the previous call for subsequent calls.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String NextToken { get; set; }
        #endregion
        
        #region Parameter PageSize
        /// <summary>
        /// <para>
        /// <para>The number of contacts that may be returned at once, which is dependent on if there
        /// are more or less contacts than the value of the PageSize. Use this parameter to paginate
        /// results. If additional contacts exist beyond the specified limit, the <c>NextToken</c>
        /// element is sent in the response. Use the <c>NextToken</c> value in subsequent requests
        /// to retrieve additional contacts.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? PageSize { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is 'Contacts'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.SimpleEmailV2.Model.ListContactsResponse).
        /// Specifying the name of a property of type Amazon.SimpleEmailV2.Model.ListContactsResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "Contacts";
        #endregion
        
        #region Parameter NoAutoIteration
        /// <summary>
        /// By default the cmdlet will auto-iterate and retrieve all results to the pipeline by performing multiple
        /// service calls. If set, the cmdlet will retrieve only the next 'page' of results using the value of NextToken
        /// as the start point.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public SwitchParameter NoAutoIteration { get; set; }
        #endregion
        
        protected override void StopProcessing()
        {
            base.StopProcessing();
            _cancellationTokenSource.Cancel();
        }
        protected override void ProcessRecord()
        {
            base.ProcessRecord();
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.SimpleEmailV2.Model.ListContactsResponse, GetSES2ContactCollectionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.AttributesToGet != null)
            {
                context.AttributesToGet = new List<System.String>(this.AttributesToGet);
            }
            context.ContactListName = this.ContactListName;
            #if MODULAR
            if (this.ContactListName == null && ParameterWasBound(nameof(this.ContactListName)))
            {
                WriteWarning("You are passing $null as a value for parameter ContactListName which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Filter_AttributeFilter_FilterGroup != null)
            {
                context.Filter_AttributeFilter_FilterGroup = new List<Amazon.SimpleEmailV2.Model.ContactAttributeFilterGroup>(this.Filter_AttributeFilter_FilterGroup);
            }
            context.Filter_AttributeFilter_LogicalOperator = this.Filter_AttributeFilter_LogicalOperator;
            context.Filter_FilteredStatus = this.Filter_FilteredStatus;
            context.TopicFilter_TopicName = this.TopicFilter_TopicName;
            context.TopicFilter_UseDefaultIfPreferenceUnavailable = this.TopicFilter_UseDefaultIfPreferenceUnavailable;
            context.NextToken = this.NextToken;
            context.PageSize = this.PageSize;
            
            // allow further manipulation of loaded context prior to processing
            PostExecutionContextLoad(context);
            
            var output = Execute(context) as CmdletOutput;
            ProcessOutput(output);
        }
        
        #region IExecutor Members
        
        public object Execute(ExecutorContext context)
        {
            var cmdletContext = context as CmdletContext;
            var useParameterSelect = this.Select.StartsWith("^");
            
            // create request and set iteration invariants
            var request = new Amazon.SimpleEmailV2.Model.ListContactsRequest();
            
            if (cmdletContext.AttributesToGet != null)
            {
                request.AttributesToGet = cmdletContext.AttributesToGet;
            }
            if (cmdletContext.ContactListName != null)
            {
                request.ContactListName = cmdletContext.ContactListName;
            }
            
             // populate Filter
            var requestFilterIsNull = true;
            request.Filter = new Amazon.SimpleEmailV2.Model.ListContactsFilter();
            Amazon.SimpleEmailV2.SubscriptionStatus requestFilter_filter_FilteredStatus = null;
            if (cmdletContext.Filter_FilteredStatus != null)
            {
                requestFilter_filter_FilteredStatus = cmdletContext.Filter_FilteredStatus;
            }
            if (requestFilter_filter_FilteredStatus != null)
            {
                request.Filter.FilteredStatus = requestFilter_filter_FilteredStatus;
                requestFilterIsNull = false;
            }
            Amazon.SimpleEmailV2.Model.ContactAttributeFilter requestFilter_filter_AttributeFilter = null;
            
             // populate AttributeFilter
            var requestFilter_filter_AttributeFilterIsNull = true;
            requestFilter_filter_AttributeFilter = new Amazon.SimpleEmailV2.Model.ContactAttributeFilter();
            List<Amazon.SimpleEmailV2.Model.ContactAttributeFilterGroup> requestFilter_filter_AttributeFilter_filter_AttributeFilter_FilterGroup = null;
            if (cmdletContext.Filter_AttributeFilter_FilterGroup != null)
            {
                requestFilter_filter_AttributeFilter_filter_AttributeFilter_FilterGroup = cmdletContext.Filter_AttributeFilter_FilterGroup;
            }
            if (requestFilter_filter_AttributeFilter_filter_AttributeFilter_FilterGroup != null)
            {
                requestFilter_filter_AttributeFilter.FilterGroups = requestFilter_filter_AttributeFilter_filter_AttributeFilter_FilterGroup;
                requestFilter_filter_AttributeFilterIsNull = false;
            }
            Amazon.SimpleEmailV2.ContactAttributeLogicalOperator requestFilter_filter_AttributeFilter_filter_AttributeFilter_LogicalOperator = null;
            if (cmdletContext.Filter_AttributeFilter_LogicalOperator != null)
            {
                requestFilter_filter_AttributeFilter_filter_AttributeFilter_LogicalOperator = cmdletContext.Filter_AttributeFilter_LogicalOperator;
            }
            if (requestFilter_filter_AttributeFilter_filter_AttributeFilter_LogicalOperator != null)
            {
                requestFilter_filter_AttributeFilter.LogicalOperator = requestFilter_filter_AttributeFilter_filter_AttributeFilter_LogicalOperator;
                requestFilter_filter_AttributeFilterIsNull = false;
            }
             // determine if requestFilter_filter_AttributeFilter should be set to null
            if (requestFilter_filter_AttributeFilterIsNull)
            {
                requestFilter_filter_AttributeFilter = null;
            }
            if (requestFilter_filter_AttributeFilter != null)
            {
                request.Filter.AttributeFilter = requestFilter_filter_AttributeFilter;
                requestFilterIsNull = false;
            }
            Amazon.SimpleEmailV2.Model.TopicFilter requestFilter_filter_TopicFilter = null;
            
             // populate TopicFilter
            var requestFilter_filter_TopicFilterIsNull = true;
            requestFilter_filter_TopicFilter = new Amazon.SimpleEmailV2.Model.TopicFilter();
            System.String requestFilter_filter_TopicFilter_topicFilter_TopicName = null;
            if (cmdletContext.TopicFilter_TopicName != null)
            {
                requestFilter_filter_TopicFilter_topicFilter_TopicName = cmdletContext.TopicFilter_TopicName;
            }
            if (requestFilter_filter_TopicFilter_topicFilter_TopicName != null)
            {
                requestFilter_filter_TopicFilter.TopicName = requestFilter_filter_TopicFilter_topicFilter_TopicName;
                requestFilter_filter_TopicFilterIsNull = false;
            }
            System.Boolean? requestFilter_filter_TopicFilter_topicFilter_UseDefaultIfPreferenceUnavailable = null;
            if (cmdletContext.TopicFilter_UseDefaultIfPreferenceUnavailable != null)
            {
                requestFilter_filter_TopicFilter_topicFilter_UseDefaultIfPreferenceUnavailable = cmdletContext.TopicFilter_UseDefaultIfPreferenceUnavailable.Value;
            }
            if (requestFilter_filter_TopicFilter_topicFilter_UseDefaultIfPreferenceUnavailable != null)
            {
                requestFilter_filter_TopicFilter.UseDefaultIfPreferenceUnavailable = requestFilter_filter_TopicFilter_topicFilter_UseDefaultIfPreferenceUnavailable.Value;
                requestFilter_filter_TopicFilterIsNull = false;
            }
             // determine if requestFilter_filter_TopicFilter should be set to null
            if (requestFilter_filter_TopicFilterIsNull)
            {
                requestFilter_filter_TopicFilter = null;
            }
            if (requestFilter_filter_TopicFilter != null)
            {
                request.Filter.TopicFilter = requestFilter_filter_TopicFilter;
                requestFilterIsNull = false;
            }
             // determine if request.Filter should be set to null
            if (requestFilterIsNull)
            {
                request.Filter = null;
            }
            if (cmdletContext.PageSize != null)
            {
                request.PageSize = cmdletContext.PageSize.Value;
            }
            
            // Initialize loop variant and commence piping
            var _nextToken = cmdletContext.NextToken;
            var _userControllingPaging = this.NoAutoIteration.IsPresent || ParameterWasBound(nameof(this.NextToken));
            
            var client = Client ?? CreateClient(_CurrentCredentials, _RegionEndpoint);
            do
            {
                request.NextToken = _nextToken;
                
                CmdletOutput output;
                
                try
                {
                    
                    var response = CallAWSServiceOperation(client, request);
                    
                    object pipelineOutput = null;
                    if (!useParameterSelect)
                    {
                        pipelineOutput = cmdletContext.Select(response, this);
                    }
                    output = new CmdletOutput
                    {
                        PipelineOutput = pipelineOutput,
                        ServiceResponse = response
                    };
                    
                    _nextToken = response.NextToken;
                }
                catch (Exception e)
                {
                    output = new CmdletOutput { ErrorResponse = e };
                }
                
                ProcessOutput(output);
                
            } while (!_userControllingPaging && AutoIterationHelpers.HasValue(_nextToken));
            
            if (useParameterSelect)
            {
                WriteObject(cmdletContext.Select(null, this));
            }
            
            
            return null;
        }
        
        public ExecutorContext CreateContext()
        {
            return new CmdletContext();
        }
        
        #endregion
        
        #region AWS Service Operation Call
        
        private Amazon.SimpleEmailV2.Model.ListContactsResponse CallAWSServiceOperation(IAmazonSimpleEmailServiceV2 client, Amazon.SimpleEmailV2.Model.ListContactsRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "Amazon Simple Email Service", "ListContacts");
            try
            {
                return client.ListContactsAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<System.String> AttributesToGet { get; set; }
            public System.String ContactListName { get; set; }
            public List<Amazon.SimpleEmailV2.Model.ContactAttributeFilterGroup> Filter_AttributeFilter_FilterGroup { get; set; }
            public Amazon.SimpleEmailV2.ContactAttributeLogicalOperator Filter_AttributeFilter_LogicalOperator { get; set; }
            public Amazon.SimpleEmailV2.SubscriptionStatus Filter_FilteredStatus { get; set; }
            public System.String TopicFilter_TopicName { get; set; }
            public System.Boolean? TopicFilter_UseDefaultIfPreferenceUnavailable { get; set; }
            public System.String NextToken { get; set; }
            public System.Int32? PageSize { get; set; }
            public System.Func<Amazon.SimpleEmailV2.Model.ListContactsResponse, GetSES2ContactCollectionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response.Contacts;
        }
        
    }
}
