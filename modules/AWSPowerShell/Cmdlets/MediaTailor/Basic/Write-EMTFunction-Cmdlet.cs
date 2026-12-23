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
using Amazon.MediaTailor;
using Amazon.MediaTailor.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.EMT
{
    /// <summary>
    /// Creates or updates a function. A function defines reusable logic that MediaTailor
    /// executes at lifecycle hooks during ad insertion. For more information about functions,
    /// see <a href="https://docs.aws.amazon.com/mediatailor/latest/ug/monetization-functions.html">Working
    /// with functions</a> in the <i>MediaTailor User Guide</i>.
    /// </summary>
    [Cmdlet("Write", "EMTFunction", SupportsShouldProcess = true, ConfirmImpact = ConfirmImpact.Medium)]
    [OutputType("Amazon.MediaTailor.Model.PutFunctionResponse")]
    [AWSCmdlet("Calls the AWS MediaTailor PutFunction API operation.", Operation = new[] {"PutFunction"}, SelectReturnType = typeof(Amazon.MediaTailor.Model.PutFunctionResponse))]
    [AWSCmdletOutput("Amazon.MediaTailor.Model.PutFunctionResponse",
        "This cmdlet returns an Amazon.MediaTailor.Model.PutFunctionResponse object containing multiple properties."
    )]
    public partial class WriteEMTFunctionCmdlet : AmazonMediaTailorClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter AwsServiceRequestConfiguration_Body
        /// <summary>
        /// <para>
        /// <para>An expression that evaluates to the request body for the AWS service API call. The
        /// body must conform to the input format that the target service operation expects. Applies
        /// only when the target operation accepts a request body. The maximum size after evaluation
        /// is 64 KB.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AwsServiceRequestConfiguration_Body { get; set; }
        #endregion
        
        #region Parameter HttpRequestConfiguration_Body
        /// <summary>
        /// <para>
        /// <para>An expression that evaluates to the request body. Used with <c>POST</c> requests.
        /// The maximum size after evaluation is 64 KB.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String HttpRequestConfiguration_Body { get; set; }
        #endregion
        
        #region Parameter VastRequestConfiguration_Body
        /// <summary>
        /// <para>
        /// <para>An expression that evaluates to the request body, for example to send an OpenRTB bid
        /// request. The expression can be up to 100,000 characters, and the body after evaluation
        /// can be up to 64 KB.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String VastRequestConfiguration_Body { get; set; }
        #endregion
        
        #region Parameter Description
        /// <summary>
        /// <para>
        /// <para>A description of the function.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Description { get; set; }
        #endregion
        
        #region Parameter FunctionId
        /// <summary>
        /// <para>
        /// <para>The identifier of the function. The identifier must be unique within your account.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyString]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        public System.String FunctionId { get; set; }
        #endregion
        
        #region Parameter ConcurrentExecutorConfiguration_FunctionList
        /// <summary>
        /// <para>
        /// <para>The list of child functions that MediaTailor runs in parallel. Each entry specifies
        /// a child function to execute and an optional run condition expression that controls
        /// whether the function runs.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.MediaTailor.Model.FunctionRef[] ConcurrentExecutorConfiguration_FunctionList { get; set; }
        #endregion
        
        #region Parameter SequentialExecutorConfiguration_FunctionList
        /// <summary>
        /// <para>
        /// <para>An ordered list of 1 to 10 steps. Each step specifies a child function to execute
        /// and an optional run condition expression that controls whether the step runs. MediaTailor
        /// executes steps in order, passing data between steps through temporary data.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public Amazon.MediaTailor.Model.FunctionRef[] SequentialExecutorConfiguration_FunctionList { get; set; }
        #endregion
        
        #region Parameter FunctionType
        /// <summary>
        /// <para>
        /// <para>The type of the function, which determines what the function can do at runtime. Valid
        /// values:</para><ul><li><para><c>CUSTOM_OUTPUT</c> evaluates expressions and produces output bindings with no external
        /// calls.</para></li><li><para><c>HTTP_REQUEST</c> makes an HTTP call to an external service and evaluates output
        /// expressions that can reference the response.</para></li><li><para><c>AWS_SERVICE_REQUEST</c> makes an authenticated request to a supported AWS service
        /// API and evaluates output expressions that can reference the response.</para></li><li><para><c>HLS_TAG_PROCESSOR</c> reads and changes HLS tags in the origin manifest at the
        /// <c>POST_ORIGIN_RESPONSE</c> lifecycle hook.</para></li><li><para><c>DASH_NODE_PROCESSOR</c> reads and changes nodes in a DASH origin manifest at the
        /// <c>POST_ORIGIN_RESPONSE</c> lifecycle hook.</para></li><li><para><c>VAST_REQUEST</c> calls a VAST endpoint, parses the response as VAST, and makes
        /// the parsed ads available to output expressions.</para></li><li><para><c>SEQUENTIAL_EXECUTOR</c> runs a sequence of child functions in order, passing data
        /// between steps through temporary data.</para></li><li><para><c>CONCURRENT_EXECUTOR</c> runs a set of child functions in parallel, up to a maximum
        /// concurrency, and combines their output when all functions complete.</para></li></ul><para>For more information, see <a href="https://docs.aws.amazon.com/mediatailor/latest/ug/monetization-functions-types.html">Function
        /// types and composition</a> in the <i>MediaTailor User Guide</i>.</para>
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.MediaTailor.FunctionType")]
        public Amazon.MediaTailor.FunctionType FunctionType { get; set; }
        #endregion
        
        #region Parameter AwsServiceRequestConfiguration_Header
        /// <summary>
        /// <para>
        /// <para>A map of HTTP header names to expression values. MediaTailor evaluates each header
        /// value expression at runtime and includes the result in the outbound request to the
        /// AWS service. Use this to pass any headers required by the target service operation.
        /// You can include a maximum of 50 headers.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AwsServiceRequestConfiguration_Headers")]
        public System.Collections.Hashtable AwsServiceRequestConfiguration_Header { get; set; }
        #endregion
        
        #region Parameter HttpRequestConfiguration_Header
        /// <summary>
        /// <para>
        /// <para>A map of HTTP header names to expression values. MediaTailor evaluates each header
        /// value expression at runtime and includes the result in the outbound HTTP request.
        /// Maximum 50 headers.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("HttpRequestConfiguration_Headers")]
        public System.Collections.Hashtable HttpRequestConfiguration_Header { get; set; }
        #endregion
        
        #region Parameter VastRequestConfiguration_Header
        /// <summary>
        /// <para>
        /// <para>A map of HTTP header names to expression values. MediaTailor evaluates each header
        /// value expression at runtime and includes the result in the outbound request. Headers
        /// beginning with <c>X-Amz-</c> are reserved by the service, and method override headers
        /// are not allowed.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("VastRequestConfiguration_Headers")]
        public System.Collections.Hashtable VastRequestConfiguration_Header { get; set; }
        #endregion
        
        #region Parameter AwsServiceRequestConfiguration_Cache_Key
        /// <summary>
        /// <para>
        /// <para>A JSONata expression that MediaTailor evaluates to a custom cache key. By default,
        /// the cache key is a hash of the HTTP URL, the request body, and the HTTP method; request
        /// headers are not included. You can specify a custom cache key expression to vary caching
        /// by request headers and more. The evaluated key must be smaller than 1 KB; otherwise
        /// the HTTP function will fail.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AwsServiceRequestConfiguration_Cache_Key { get; set; }
        #endregion
        
        #region Parameter HttpRequestConfiguration_Cache_Key
        /// <summary>
        /// <para>
        /// <para>A JSONata expression that MediaTailor evaluates to a custom cache key. By default,
        /// the cache key is a hash of the HTTP URL, the request body, and the HTTP method; request
        /// headers are not included. You can specify a custom cache key expression to vary caching
        /// by request headers and more. The evaluated key must be smaller than 1 KB; otherwise
        /// the HTTP function will fail.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String HttpRequestConfiguration_Cache_Key { get; set; }
        #endregion
        
        #region Parameter VastRequestConfiguration_Cache_Key
        /// <summary>
        /// <para>
        /// <para>A JSONata expression that MediaTailor evaluates to a custom cache key. By default,
        /// the cache key is a hash of the HTTP URL, the request body, and the HTTP method; request
        /// headers are not included. You can specify a custom cache key expression to vary caching
        /// by request headers and more. The evaluated key must be smaller than 1 KB; otherwise
        /// the HTTP function will fail.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String VastRequestConfiguration_Cache_Key { get; set; }
        #endregion
        
        #region Parameter ConcurrentExecutorConfiguration_MaxConcurrency
        /// <summary>
        /// <para>
        /// <para>The maximum number of child functions that MediaTailor runs simultaneously. When the
        /// list contains more functions than <c>MaxConcurrency</c>, MediaTailor starts additional
        /// functions as running ones complete, so that no more than <c>MaxConcurrency</c> functions
        /// run at the same time.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Int32? ConcurrentExecutorConfiguration_MaxConcurrency { get; set; }
        #endregion
        
        #region Parameter AwsServiceRequestConfiguration_MethodType
        /// <summary>
        /// <para>
        /// <para>Specifies how the function sends the request to the target service. The value must
        /// match what the target service operation requires. Valid values:</para><ul><li><para><c>GET</c> – Retrieves data from the target service.</para></li><li><para><c>POST</c> – Submits a request body to the target service.</para></li></ul>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.MediaTailor.MethodType")]
        public Amazon.MediaTailor.MethodType AwsServiceRequestConfiguration_MethodType { get; set; }
        #endregion
        
        #region Parameter HttpRequestConfiguration_MethodType
        /// <summary>
        /// <para>
        /// <para>The HTTP method for the request. Valid values: <c>GET</c> and <c>POST</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.MediaTailor.MethodType")]
        public Amazon.MediaTailor.MethodType HttpRequestConfiguration_MethodType { get; set; }
        #endregion
        
        #region Parameter VastRequestConfiguration_MethodType
        /// <summary>
        /// <para>
        /// <para>The HTTP method for the request to the VAST endpoint. Valid values: <c>GET</c> and
        /// <c>POST</c>. Use <c>POST</c> to send a bid request body, such as an OpenRTB payload.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.MediaTailor.MethodType")]
        public Amazon.MediaTailor.MethodType VastRequestConfiguration_MethodType { get; set; }
        #endregion
        
        #region Parameter DashNodeProcessorConfiguration_NodeFilter
        /// <summary>
        /// <para>
        /// <para>A list of DASH node types used as the node filter for function evaluation. Currently
        /// supported values:</para><ul><li><para><c>EVENT_SCTE_35_BINARY</c> matches Event nodes in an EventStream whose <c>schemeIdUri</c>
        /// is <c>urn:scte:scte35:2014:xml+bin</c>.</para></li><li><para><c>EVENT_SCTE_35_SPLICE_INFO</c> matches Event nodes in an EventStream whose <c>schemeIdUri</c>
        /// is <c>urn:scte:scte35:2013:xml</c>.</para></li></ul><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] DashNodeProcessorConfiguration_NodeFilter { get; set; }
        #endregion
        
        #region Parameter AwsServiceRequestConfiguration_Output
        /// <summary>
        /// <para>
        /// <para>A map of output bindings. Each key is a namespaced output path, such as <c>player_params.device_type</c>.
        /// Each value is an expression that MediaTailor evaluates at runtime and can reference
        /// the <c>response</c> object from the target service. For more information, see <a href="https://docs.aws.amazon.com/mediatailor/latest/ug/monetization-functions-jsonata.html">JSONata
        /// expression reference</a> in the <i>MediaTailor User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable AwsServiceRequestConfiguration_Output { get; set; }
        #endregion
        
        #region Parameter ConcurrentExecutorConfiguration_Output
        /// <summary>
        /// <para>
        /// <para>A map of output bindings that controls which bindings the executor commits to the
        /// session state after all child functions complete. Each key is a namespaced output
        /// path, and each value is an expression that MediaTailor evaluates against the combined
        /// results of the child functions.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable ConcurrentExecutorConfiguration_Output { get; set; }
        #endregion
        
        #region Parameter CustomOutputConfiguration_Output
        /// <summary>
        /// <para>
        /// <para>A map of output bindings. Each key is a namespaced output path (such as <c>player_params.device_type</c>
        /// or <c>temp.variant</c>), and each value is an expression that MediaTailor evaluates
        /// at runtime against the current session state. For more information about expression
        /// syntax, see <a href="https://docs.aws.amazon.com/mediatailor/latest/ug/monetization-functions-jsonata.html">JSONata
        /// expression reference</a> in the <i>MediaTailor User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable CustomOutputConfiguration_Output { get; set; }
        #endregion
        
        #region Parameter DashNodeProcessorConfiguration_Output
        /// <summary>
        /// <para>
        /// <para>A map of output bindings that MediaTailor evaluates for each DASH node that matches
        /// <c>NodeFilter</c> and, when specified, passes <c>RunCondition</c>. The required <c>node</c>
        /// binding must return exactly one node action: <c>$updateNode</c>, <c>$removeNode</c>,
        /// or <c>$passthroughNode</c>. Optional <c>player_params.&lt;name&gt;</c> bindings write
        /// strings, numbers, or booleans that persist for the player session. Optional <c>temp.&lt;name&gt;</c>
        /// bindings hold any JSON value for the current invocation and are not persisted. For
        /// more information about expression syntax, see <a href="https://docs.aws.amazon.com/mediatailor/latest/ug/monetization-functions-jsonata.html">JSONata
        /// expression reference</a> in the <i>MediaTailor User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable DashNodeProcessorConfiguration_Output { get; set; }
        #endregion
        
        #region Parameter HlsTagProcessorConfiguration_Output
        /// <summary>
        /// <para>
        /// <para>A map of output bindings that MediaTailor evaluates for each HLS tag that matches
        /// <c>TagFilter</c> and, when specified, passes <c>RunCondition</c>. The required <c>tag</c>
        /// binding must return exactly one tag action: <c>$updateTag</c>, <c>$removeTag</c>,
        /// or <c>$passthroughTag</c>. Optional <c>player_params.&lt;name&gt;</c> bindings write
        /// strings, numbers, or booleans that persist for the player session. Optional <c>temp.&lt;name&gt;</c>
        /// bindings hold any JSON value for the current invocation and are not persisted. For
        /// more information about expression syntax, see <a href="https://docs.aws.amazon.com/mediatailor/latest/ug/monetization-functions-jsonata.html">JSONata
        /// expression reference</a> in the <i>MediaTailor User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable HlsTagProcessorConfiguration_Output { get; set; }
        #endregion
        
        #region Parameter HttpRequestConfiguration_Output
        /// <summary>
        /// <para>
        /// <para>A map of output bindings. Each key is a namespaced output path (such as <c>player_params.device_type</c>
        /// or <c>temp.identity</c>), and each value is an expression that MediaTailor evaluates
        /// at runtime. Output expressions in an <c>HTTP_REQUEST</c> function can reference the
        /// <c>response</c> object returned by the HTTP call. For more information about expression
        /// syntax, see <a href="https://docs.aws.amazon.com/mediatailor/latest/ug/monetization-functions-jsonata.html">JSONata
        /// expression reference</a> in the <i>MediaTailor User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable HttpRequestConfiguration_Output { get; set; }
        #endregion
        
        #region Parameter SequentialExecutorConfiguration_Output
        /// <summary>
        /// <para>
        /// <para>An optional map of output bindings that controls which bindings the sequence commits
        /// to the session state after all steps complete. If omitted, MediaTailor commits all
        /// accumulated output bindings from all child steps.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable SequentialExecutorConfiguration_Output { get; set; }
        #endregion
        
        #region Parameter VastRequestConfiguration_Output
        /// <summary>
        /// <para>
        /// <para>A map of output bindings. Each key is a namespaced output path (such as <c>temp.wrappedAds</c>),
        /// and each value is an expression that MediaTailor evaluates at runtime. Output expressions
        /// in a <c>VAST_REQUEST</c> function can reference the <c>response</c> object, which
        /// exposes <c>response.parsedAds</c> — the ads parsed from the VAST response after schema
        /// validation and wrapper resolution — and <c>response.statusCode</c>. For more information
        /// about expression syntax, see <a href="https://docs.aws.amazon.com/mediatailor/latest/ug/monetization-functions-jsonata.html">JSONata
        /// expression reference</a> in the <i>MediaTailor User Guide</i>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Collections.Hashtable VastRequestConfiguration_Output { get; set; }
        #endregion
        
        #region Parameter AwsServiceRequestConfiguration_RequestTimeoutMillisecond
        /// <summary>
        /// <para>
        /// <para>The maximum time, in milliseconds, that MediaTailor waits for a response from the
        /// AWS service. If the call exceeds this timeout, MediaTailor sets the response status
        /// code to <c>null</c> and proceeds with output expression evaluation. Valid values:
        /// <c>100</c> to <c>2000</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AwsServiceRequestConfiguration_RequestTimeoutMilliseconds")]
        public System.Int32? AwsServiceRequestConfiguration_RequestTimeoutMillisecond { get; set; }
        #endregion
        
        #region Parameter HttpRequestConfiguration_RequestTimeoutMillisecond
        /// <summary>
        /// <para>
        /// <para>The maximum time, in milliseconds, that MediaTailor waits for a response from the
        /// external service. If the call exceeds this timeout, MediaTailor sets the response
        /// status code to <c>null</c> and proceeds with output expression evaluation. Valid values:
        /// <c>100</c> to <c>2000</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("HttpRequestConfiguration_RequestTimeoutMilliseconds")]
        public System.Int32? HttpRequestConfiguration_RequestTimeoutMillisecond { get; set; }
        #endregion
        
        #region Parameter VastRequestConfiguration_RequestTimeoutMillisecond
        /// <summary>
        /// <para>
        /// <para>The maximum time, in milliseconds, that MediaTailor waits for a response from the
        /// VAST endpoint. The timeout covers the entire response, including any wrapper redirects
        /// that MediaTailor follows. If the call exceeds this timeout, MediaTailor proceeds with
        /// an empty ad list and continues output expression evaluation. Valid values: <c>100</c>
        /// to <c>2000</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("VastRequestConfiguration_RequestTimeoutMilliseconds")]
        public System.Int32? VastRequestConfiguration_RequestTimeoutMillisecond { get; set; }
        #endregion
        
        #region Parameter DashNodeProcessorConfiguration_RunCondition
        /// <summary>
        /// <para>
        /// JSONata expression that must evaluate to
        /// true for the processor to run.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String DashNodeProcessorConfiguration_RunCondition { get; set; }
        #endregion
        
        #region Parameter HlsTagProcessorConfiguration_RunCondition
        /// <summary>
        /// <para>
        /// JSONata expression that must evaluate to
        /// true for the processor to run.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String HlsTagProcessorConfiguration_RunCondition { get; set; }
        #endregion
        
        #region Parameter AwsServiceRequestConfiguration_Runtime
        /// <summary>
        /// <para>
        /// <para>The expression language used to evaluate expressions in the function configuration.
        /// The only supported value is <c>JSONata</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.MediaTailor.RuntimeType")]
        public Amazon.MediaTailor.RuntimeType AwsServiceRequestConfiguration_Runtime { get; set; }
        #endregion
        
        #region Parameter ConcurrentExecutorConfiguration_Runtime
        /// <summary>
        /// <para>
        /// <para>The expression language used to evaluate expressions in the function configuration.
        /// Set this to <c>JSONata</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.MediaTailor.RuntimeType")]
        public Amazon.MediaTailor.RuntimeType ConcurrentExecutorConfiguration_Runtime { get; set; }
        #endregion
        
        #region Parameter CustomOutputConfiguration_Runtime
        /// <summary>
        /// <para>
        /// <para>The expression language used to evaluate expressions in the function configuration.
        /// Set this to <c>JSONata</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.MediaTailor.RuntimeType")]
        public Amazon.MediaTailor.RuntimeType CustomOutputConfiguration_Runtime { get; set; }
        #endregion
        
        #region Parameter DashNodeProcessorConfiguration_Runtime
        /// <summary>
        /// <para>
        /// <para>The expression language used to evaluate expressions in the function configuration.
        /// The only supported value is <c>JSONATA</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.MediaTailor.RuntimeType")]
        public Amazon.MediaTailor.RuntimeType DashNodeProcessorConfiguration_Runtime { get; set; }
        #endregion
        
        #region Parameter HlsTagProcessorConfiguration_Runtime
        /// <summary>
        /// <para>
        /// <para>The expression language used to evaluate expressions in the function configuration.
        /// The only supported value is <c>JSONATA</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.MediaTailor.RuntimeType")]
        public Amazon.MediaTailor.RuntimeType HlsTagProcessorConfiguration_Runtime { get; set; }
        #endregion
        
        #region Parameter HttpRequestConfiguration_Runtime
        /// <summary>
        /// <para>
        /// <para>The expression language used to evaluate expressions in the function configuration.
        /// Set this to <c>JSONata</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.MediaTailor.RuntimeType")]
        public Amazon.MediaTailor.RuntimeType HttpRequestConfiguration_Runtime { get; set; }
        #endregion
        
        #region Parameter SequentialExecutorConfiguration_Runtime
        /// <summary>
        /// <para>
        /// <para>The expression language used to evaluate expressions in the function configuration.
        /// Set this to <c>JSONata</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.MediaTailor.RuntimeType")]
        public Amazon.MediaTailor.RuntimeType SequentialExecutorConfiguration_Runtime { get; set; }
        #endregion
        
        #region Parameter VastRequestConfiguration_Runtime
        /// <summary>
        /// <para>
        /// <para>The expression language used to evaluate expressions in the function configuration.
        /// Set this to <c>JSONata</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.MediaTailor.RuntimeType")]
        public Amazon.MediaTailor.RuntimeType VastRequestConfiguration_Runtime { get; set; }
        #endregion
        
        #region Parameter HlsTagProcessorConfiguration_TagFilter
        /// <summary>
        /// <para>
        /// <para>A list of HLS tag names that trigger function evaluation. Specify <c>["EXT-X-DATERANGE"]</c>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] HlsTagProcessorConfiguration_TagFilter { get; set; }
        #endregion
        
        #region Parameter Tag
        /// <summary>
        /// <para>
        /// <para>The tags to assign to the function. Tags are key-value pairs that you can associate
        /// with Amazon resources to help with organization, access control, and cost tracking.
        /// For more information, see <a href="https://docs.aws.amazon.com/mediatailor/latest/ug/tagging.html">Tagging
        /// AWS Elemental MediaTailor Resources</a>.</para><para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Tags")]
        public System.Collections.Hashtable Tag { get; set; }
        #endregion
        
        #region Parameter AwsServiceRequestConfiguration_TargetRegion
        /// <summary>
        /// <para>
        /// <para>The AWS Region for the target service. Specify a static Region code (for example,
        /// <c>us-east-1</c>) or a JSONata expression that resolves to a Region code at runtime
        /// (for example, <c>{%inference.region%}</c>).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AwsServiceRequestConfiguration_TargetRegion { get; set; }
        #endregion
        
        #region Parameter AwsServiceRequestConfiguration_TargetService
        /// <summary>
        /// <para>
        /// <para>The AWS service to call. Valid value: <c>elemental-inference</c> (AWS Elemental Inference).</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AwsServiceRequestConfiguration_TargetService { get; set; }
        #endregion
        
        #region Parameter ConcurrentExecutorConfiguration_TimeoutMillisecond
        /// <summary>
        /// <para>
        /// <para>The maximum time, in milliseconds, for all child functions to complete. This timeout
        /// covers every function in the list, including any HTTP calls the child functions make.
        /// If the executor exceeds this timeout, MediaTailor discards all output from the executor
        /// and proceeds with default behavior.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("ConcurrentExecutorConfiguration_TimeoutMilliseconds")]
        public System.Int32? ConcurrentExecutorConfiguration_TimeoutMillisecond { get; set; }
        #endregion
        
        #region Parameter SequentialExecutorConfiguration_TimeoutMillisecond
        /// <summary>
        /// <para>
        /// <para>The maximum time, in milliseconds, for the entire sequence to complete. This timeout
        /// covers all steps, including any HTTP calls made by child functions. If the sequence
        /// exceeds this timeout, MediaTailor discards all output from the sequence and proceeds
        /// with default behavior.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("SequentialExecutorConfiguration_TimeoutMilliseconds")]
        public System.Int32? SequentialExecutorConfiguration_TimeoutMillisecond { get; set; }
        #endregion
        
        #region Parameter AwsServiceRequestConfiguration_Cache_TtlMaximumSecond
        /// <summary>
        /// <para>
        /// <para>The upper bound, in seconds, on how long MediaTailor caches a response. This value
        /// must be greater than or equal to <c>TtlMinimumSeconds</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AwsServiceRequestConfiguration_Cache_TtlMaximumSeconds")]
        public System.Int32? AwsServiceRequestConfiguration_Cache_TtlMaximumSecond { get; set; }
        #endregion
        
        #region Parameter HttpRequestConfiguration_Cache_TtlMaximumSecond
        /// <summary>
        /// <para>
        /// <para>The upper bound, in seconds, on how long MediaTailor caches a response. This value
        /// must be greater than or equal to <c>TtlMinimumSeconds</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("HttpRequestConfiguration_Cache_TtlMaximumSeconds")]
        public System.Int32? HttpRequestConfiguration_Cache_TtlMaximumSecond { get; set; }
        #endregion
        
        #region Parameter VastRequestConfiguration_Cache_TtlMaximumSecond
        /// <summary>
        /// <para>
        /// <para>The upper bound, in seconds, on how long MediaTailor caches a response. This value
        /// must be greater than or equal to <c>TtlMinimumSeconds</c>.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("VastRequestConfiguration_Cache_TtlMaximumSeconds")]
        public System.Int32? VastRequestConfiguration_Cache_TtlMaximumSecond { get; set; }
        #endregion
        
        #region Parameter AwsServiceRequestConfiguration_Cache_TtlMinimumSecond
        /// <summary>
        /// <para>
        /// <para>The lower bound, in seconds, on how long MediaTailor caches a response. MediaTailor
        /// also uses this value as the cache duration when a response has no <c>Cache-Control</c><c>max-age</c> directive.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("AwsServiceRequestConfiguration_Cache_TtlMinimumSeconds")]
        public System.Int32? AwsServiceRequestConfiguration_Cache_TtlMinimumSecond { get; set; }
        #endregion
        
        #region Parameter HttpRequestConfiguration_Cache_TtlMinimumSecond
        /// <summary>
        /// <para>
        /// <para>The lower bound, in seconds, on how long MediaTailor caches a response. MediaTailor
        /// also uses this value as the cache duration when a response has no <c>Cache-Control</c><c>max-age</c> directive.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("HttpRequestConfiguration_Cache_TtlMinimumSeconds")]
        public System.Int32? HttpRequestConfiguration_Cache_TtlMinimumSecond { get; set; }
        #endregion
        
        #region Parameter VastRequestConfiguration_Cache_TtlMinimumSecond
        /// <summary>
        /// <para>
        /// <para>The lower bound, in seconds, on how long MediaTailor caches a response. MediaTailor
        /// also uses this value as the cache duration when a response has no <c>Cache-Control</c><c>max-age</c> directive.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("VastRequestConfiguration_Cache_TtlMinimumSeconds")]
        public System.Int32? VastRequestConfiguration_Cache_TtlMinimumSecond { get; set; }
        #endregion
        
        #region Parameter AwsServiceRequestConfiguration_Url
        /// <summary>
        /// <para>
        /// <para>An expression that evaluates to the endpoint URL for the target AWS service API operation.
        /// Use <c>{%...%}</c> delimiters for dynamic expressions. The URL must correspond to
        /// a valid endpoint for the service specified in <c>TargetService</c>. The maximum length
        /// after evaluation is 2,048 characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AwsServiceRequestConfiguration_Url { get; set; }
        #endregion
        
        #region Parameter HttpRequestConfiguration_Url
        /// <summary>
        /// <para>
        /// <para>An expression that evaluates to the request URL. Use <c>{%...%}</c> delimiters for
        /// dynamic expressions. The maximum length after evaluation is 2,048 characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String HttpRequestConfiguration_Url { get; set; }
        #endregion
        
        #region Parameter VastRequestConfiguration_Url
        /// <summary>
        /// <para>
        /// <para>An expression that evaluates to the VAST endpoint URL. Use <c>{%...%}</c> delimiters
        /// for dynamic expressions. A literal value must be an <c>https://</c> URL. The expression
        /// can be up to 25,000 characters, and the URL after evaluation can be up to 2,048 characters.</para>
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String VastRequestConfiguration_Url { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.MediaTailor.Model.PutFunctionResponse).
        /// Specifying the name of a property of type Amazon.MediaTailor.Model.PutFunctionResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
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
            
            var resourceIdentifiersText = FormatParameterValuesForConfirmationMsg(nameof(this.FunctionId), MyInvocation.BoundParameters);
            if (!ConfirmShouldProceed(this.Force.IsPresent, resourceIdentifiersText, "Write-EMTFunction (PutFunction)"))
            {
                return;
            }
            
            var context = new CmdletContext();
            
            // allow for manipulation of parameters prior to loading into context
            PreExecutionContextLoad(context);
            
            if (ParameterWasBound(nameof(this.Select)))
            {
                context.Select = CreateSelectDelegate<Amazon.MediaTailor.Model.PutFunctionResponse, WriteEMTFunctionCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            context.AwsServiceRequestConfiguration_Body = this.AwsServiceRequestConfiguration_Body;
            context.AwsServiceRequestConfiguration_Cache_Key = this.AwsServiceRequestConfiguration_Cache_Key;
            context.AwsServiceRequestConfiguration_Cache_TtlMaximumSecond = this.AwsServiceRequestConfiguration_Cache_TtlMaximumSecond;
            context.AwsServiceRequestConfiguration_Cache_TtlMinimumSecond = this.AwsServiceRequestConfiguration_Cache_TtlMinimumSecond;
            if (this.AwsServiceRequestConfiguration_Header != null)
            {
                context.AwsServiceRequestConfiguration_Header = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.AwsServiceRequestConfiguration_Header.Keys)
                {
                    context.AwsServiceRequestConfiguration_Header.Add((String)hashKey, (System.String)(this.AwsServiceRequestConfiguration_Header[hashKey]));
                }
            }
            context.AwsServiceRequestConfiguration_MethodType = this.AwsServiceRequestConfiguration_MethodType;
            if (this.AwsServiceRequestConfiguration_Output != null)
            {
                context.AwsServiceRequestConfiguration_Output = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.AwsServiceRequestConfiguration_Output.Keys)
                {
                    context.AwsServiceRequestConfiguration_Output.Add((String)hashKey, (System.String)(this.AwsServiceRequestConfiguration_Output[hashKey]));
                }
            }
            context.AwsServiceRequestConfiguration_RequestTimeoutMillisecond = this.AwsServiceRequestConfiguration_RequestTimeoutMillisecond;
            context.AwsServiceRequestConfiguration_Runtime = this.AwsServiceRequestConfiguration_Runtime;
            context.AwsServiceRequestConfiguration_TargetRegion = this.AwsServiceRequestConfiguration_TargetRegion;
            context.AwsServiceRequestConfiguration_TargetService = this.AwsServiceRequestConfiguration_TargetService;
            context.AwsServiceRequestConfiguration_Url = this.AwsServiceRequestConfiguration_Url;
            if (this.ConcurrentExecutorConfiguration_FunctionList != null)
            {
                context.ConcurrentExecutorConfiguration_FunctionList = new List<Amazon.MediaTailor.Model.FunctionRef>(this.ConcurrentExecutorConfiguration_FunctionList);
            }
            context.ConcurrentExecutorConfiguration_MaxConcurrency = this.ConcurrentExecutorConfiguration_MaxConcurrency;
            if (this.ConcurrentExecutorConfiguration_Output != null)
            {
                context.ConcurrentExecutorConfiguration_Output = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.ConcurrentExecutorConfiguration_Output.Keys)
                {
                    context.ConcurrentExecutorConfiguration_Output.Add((String)hashKey, (System.String)(this.ConcurrentExecutorConfiguration_Output[hashKey]));
                }
            }
            context.ConcurrentExecutorConfiguration_Runtime = this.ConcurrentExecutorConfiguration_Runtime;
            context.ConcurrentExecutorConfiguration_TimeoutMillisecond = this.ConcurrentExecutorConfiguration_TimeoutMillisecond;
            if (this.CustomOutputConfiguration_Output != null)
            {
                context.CustomOutputConfiguration_Output = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.CustomOutputConfiguration_Output.Keys)
                {
                    context.CustomOutputConfiguration_Output.Add((String)hashKey, (System.String)(this.CustomOutputConfiguration_Output[hashKey]));
                }
            }
            context.CustomOutputConfiguration_Runtime = this.CustomOutputConfiguration_Runtime;
            if (this.DashNodeProcessorConfiguration_NodeFilter != null)
            {
                context.DashNodeProcessorConfiguration_NodeFilter = new List<System.String>(this.DashNodeProcessorConfiguration_NodeFilter);
            }
            if (this.DashNodeProcessorConfiguration_Output != null)
            {
                context.DashNodeProcessorConfiguration_Output = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.DashNodeProcessorConfiguration_Output.Keys)
                {
                    context.DashNodeProcessorConfiguration_Output.Add((String)hashKey, (System.String)(this.DashNodeProcessorConfiguration_Output[hashKey]));
                }
            }
            context.DashNodeProcessorConfiguration_RunCondition = this.DashNodeProcessorConfiguration_RunCondition;
            context.DashNodeProcessorConfiguration_Runtime = this.DashNodeProcessorConfiguration_Runtime;
            context.Description = this.Description;
            context.FunctionId = this.FunctionId;
            #if MODULAR
            if (this.FunctionId == null && ParameterWasBound(nameof(this.FunctionId)))
            {
                WriteWarning("You are passing $null as a value for parameter FunctionId which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.FunctionType = this.FunctionType;
            #if MODULAR
            if (this.FunctionType == null && ParameterWasBound(nameof(this.FunctionType)))
            {
                WriteWarning("You are passing $null as a value for parameter FunctionType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.HlsTagProcessorConfiguration_Output != null)
            {
                context.HlsTagProcessorConfiguration_Output = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.HlsTagProcessorConfiguration_Output.Keys)
                {
                    context.HlsTagProcessorConfiguration_Output.Add((String)hashKey, (System.String)(this.HlsTagProcessorConfiguration_Output[hashKey]));
                }
            }
            context.HlsTagProcessorConfiguration_RunCondition = this.HlsTagProcessorConfiguration_RunCondition;
            context.HlsTagProcessorConfiguration_Runtime = this.HlsTagProcessorConfiguration_Runtime;
            if (this.HlsTagProcessorConfiguration_TagFilter != null)
            {
                context.HlsTagProcessorConfiguration_TagFilter = new List<System.String>(this.HlsTagProcessorConfiguration_TagFilter);
            }
            context.HttpRequestConfiguration_Body = this.HttpRequestConfiguration_Body;
            context.HttpRequestConfiguration_Cache_Key = this.HttpRequestConfiguration_Cache_Key;
            context.HttpRequestConfiguration_Cache_TtlMaximumSecond = this.HttpRequestConfiguration_Cache_TtlMaximumSecond;
            context.HttpRequestConfiguration_Cache_TtlMinimumSecond = this.HttpRequestConfiguration_Cache_TtlMinimumSecond;
            if (this.HttpRequestConfiguration_Header != null)
            {
                context.HttpRequestConfiguration_Header = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.HttpRequestConfiguration_Header.Keys)
                {
                    context.HttpRequestConfiguration_Header.Add((String)hashKey, (System.String)(this.HttpRequestConfiguration_Header[hashKey]));
                }
            }
            context.HttpRequestConfiguration_MethodType = this.HttpRequestConfiguration_MethodType;
            if (this.HttpRequestConfiguration_Output != null)
            {
                context.HttpRequestConfiguration_Output = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.HttpRequestConfiguration_Output.Keys)
                {
                    context.HttpRequestConfiguration_Output.Add((String)hashKey, (System.String)(this.HttpRequestConfiguration_Output[hashKey]));
                }
            }
            context.HttpRequestConfiguration_RequestTimeoutMillisecond = this.HttpRequestConfiguration_RequestTimeoutMillisecond;
            context.HttpRequestConfiguration_Runtime = this.HttpRequestConfiguration_Runtime;
            context.HttpRequestConfiguration_Url = this.HttpRequestConfiguration_Url;
            if (this.SequentialExecutorConfiguration_FunctionList != null)
            {
                context.SequentialExecutorConfiguration_FunctionList = new List<Amazon.MediaTailor.Model.FunctionRef>(this.SequentialExecutorConfiguration_FunctionList);
            }
            if (this.SequentialExecutorConfiguration_Output != null)
            {
                context.SequentialExecutorConfiguration_Output = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.SequentialExecutorConfiguration_Output.Keys)
                {
                    context.SequentialExecutorConfiguration_Output.Add((String)hashKey, (System.String)(this.SequentialExecutorConfiguration_Output[hashKey]));
                }
            }
            context.SequentialExecutorConfiguration_Runtime = this.SequentialExecutorConfiguration_Runtime;
            context.SequentialExecutorConfiguration_TimeoutMillisecond = this.SequentialExecutorConfiguration_TimeoutMillisecond;
            if (this.Tag != null)
            {
                context.Tag = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Tag.Keys)
                {
                    context.Tag.Add((String)hashKey, (System.String)(this.Tag[hashKey]));
                }
            }
            context.VastRequestConfiguration_Body = this.VastRequestConfiguration_Body;
            context.VastRequestConfiguration_Cache_Key = this.VastRequestConfiguration_Cache_Key;
            context.VastRequestConfiguration_Cache_TtlMaximumSecond = this.VastRequestConfiguration_Cache_TtlMaximumSecond;
            context.VastRequestConfiguration_Cache_TtlMinimumSecond = this.VastRequestConfiguration_Cache_TtlMinimumSecond;
            if (this.VastRequestConfiguration_Header != null)
            {
                context.VastRequestConfiguration_Header = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.VastRequestConfiguration_Header.Keys)
                {
                    context.VastRequestConfiguration_Header.Add((String)hashKey, (System.String)(this.VastRequestConfiguration_Header[hashKey]));
                }
            }
            context.VastRequestConfiguration_MethodType = this.VastRequestConfiguration_MethodType;
            if (this.VastRequestConfiguration_Output != null)
            {
                context.VastRequestConfiguration_Output = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.VastRequestConfiguration_Output.Keys)
                {
                    context.VastRequestConfiguration_Output.Add((String)hashKey, (System.String)(this.VastRequestConfiguration_Output[hashKey]));
                }
            }
            context.VastRequestConfiguration_RequestTimeoutMillisecond = this.VastRequestConfiguration_RequestTimeoutMillisecond;
            context.VastRequestConfiguration_Runtime = this.VastRequestConfiguration_Runtime;
            context.VastRequestConfiguration_Url = this.VastRequestConfiguration_Url;
            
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
            var request = new Amazon.MediaTailor.Model.PutFunctionRequest();
            
            
             // populate AwsServiceRequestConfiguration
            var requestAwsServiceRequestConfigurationIsNull = true;
            request.AwsServiceRequestConfiguration = new Amazon.MediaTailor.Model.AwsServiceRequestConfiguration();
            System.String requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Body = null;
            if (cmdletContext.AwsServiceRequestConfiguration_Body != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Body = cmdletContext.AwsServiceRequestConfiguration_Body;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Body != null)
            {
                request.AwsServiceRequestConfiguration.Body = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Body;
                requestAwsServiceRequestConfigurationIsNull = false;
            }
            Dictionary<System.String, System.String> requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Header = null;
            if (cmdletContext.AwsServiceRequestConfiguration_Header != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Header = cmdletContext.AwsServiceRequestConfiguration_Header;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Header != null)
            {
                request.AwsServiceRequestConfiguration.Headers = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Header;
                requestAwsServiceRequestConfigurationIsNull = false;
            }
            Amazon.MediaTailor.MethodType requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_MethodType = null;
            if (cmdletContext.AwsServiceRequestConfiguration_MethodType != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_MethodType = cmdletContext.AwsServiceRequestConfiguration_MethodType;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_MethodType != null)
            {
                request.AwsServiceRequestConfiguration.MethodType = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_MethodType;
                requestAwsServiceRequestConfigurationIsNull = false;
            }
            Dictionary<System.String, System.String> requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Output = null;
            if (cmdletContext.AwsServiceRequestConfiguration_Output != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Output = cmdletContext.AwsServiceRequestConfiguration_Output;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Output != null)
            {
                request.AwsServiceRequestConfiguration.Output = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Output;
                requestAwsServiceRequestConfigurationIsNull = false;
            }
            System.Int32? requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_RequestTimeoutMillisecond = null;
            if (cmdletContext.AwsServiceRequestConfiguration_RequestTimeoutMillisecond != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_RequestTimeoutMillisecond = cmdletContext.AwsServiceRequestConfiguration_RequestTimeoutMillisecond.Value;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_RequestTimeoutMillisecond != null)
            {
                request.AwsServiceRequestConfiguration.RequestTimeoutMilliseconds = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_RequestTimeoutMillisecond.Value;
                requestAwsServiceRequestConfigurationIsNull = false;
            }
            Amazon.MediaTailor.RuntimeType requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Runtime = null;
            if (cmdletContext.AwsServiceRequestConfiguration_Runtime != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Runtime = cmdletContext.AwsServiceRequestConfiguration_Runtime;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Runtime != null)
            {
                request.AwsServiceRequestConfiguration.Runtime = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Runtime;
                requestAwsServiceRequestConfigurationIsNull = false;
            }
            System.String requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_TargetRegion = null;
            if (cmdletContext.AwsServiceRequestConfiguration_TargetRegion != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_TargetRegion = cmdletContext.AwsServiceRequestConfiguration_TargetRegion;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_TargetRegion != null)
            {
                request.AwsServiceRequestConfiguration.TargetRegion = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_TargetRegion;
                requestAwsServiceRequestConfigurationIsNull = false;
            }
            System.String requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_TargetService = null;
            if (cmdletContext.AwsServiceRequestConfiguration_TargetService != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_TargetService = cmdletContext.AwsServiceRequestConfiguration_TargetService;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_TargetService != null)
            {
                request.AwsServiceRequestConfiguration.TargetService = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_TargetService;
                requestAwsServiceRequestConfigurationIsNull = false;
            }
            System.String requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Url = null;
            if (cmdletContext.AwsServiceRequestConfiguration_Url != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Url = cmdletContext.AwsServiceRequestConfiguration_Url;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Url != null)
            {
                request.AwsServiceRequestConfiguration.Url = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Url;
                requestAwsServiceRequestConfigurationIsNull = false;
            }
            Amazon.MediaTailor.Model.HttpRequestCacheConfiguration requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache = null;
            
             // populate Cache
            var requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_CacheIsNull = true;
            requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache = new Amazon.MediaTailor.Model.HttpRequestCacheConfiguration();
            System.String requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_Key = null;
            if (cmdletContext.AwsServiceRequestConfiguration_Cache_Key != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_Key = cmdletContext.AwsServiceRequestConfiguration_Cache_Key;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_Key != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache.Key = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_Key;
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_CacheIsNull = false;
            }
            System.Int32? requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_TtlMaximumSecond = null;
            if (cmdletContext.AwsServiceRequestConfiguration_Cache_TtlMaximumSecond != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_TtlMaximumSecond = cmdletContext.AwsServiceRequestConfiguration_Cache_TtlMaximumSecond.Value;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_TtlMaximumSecond != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache.TtlMaximumSeconds = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_TtlMaximumSecond.Value;
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_CacheIsNull = false;
            }
            System.Int32? requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_TtlMinimumSecond = null;
            if (cmdletContext.AwsServiceRequestConfiguration_Cache_TtlMinimumSecond != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_TtlMinimumSecond = cmdletContext.AwsServiceRequestConfiguration_Cache_TtlMinimumSecond.Value;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_TtlMinimumSecond != null)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache.TtlMinimumSeconds = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache_awsServiceRequestConfiguration_Cache_TtlMinimumSecond.Value;
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_CacheIsNull = false;
            }
             // determine if requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache should be set to null
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_CacheIsNull)
            {
                requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache = null;
            }
            if (requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache != null)
            {
                request.AwsServiceRequestConfiguration.Cache = requestAwsServiceRequestConfiguration_awsServiceRequestConfiguration_Cache;
                requestAwsServiceRequestConfigurationIsNull = false;
            }
             // determine if request.AwsServiceRequestConfiguration should be set to null
            if (requestAwsServiceRequestConfigurationIsNull)
            {
                request.AwsServiceRequestConfiguration = null;
            }
            
             // populate ConcurrentExecutorConfiguration
            var requestConcurrentExecutorConfigurationIsNull = true;
            request.ConcurrentExecutorConfiguration = new Amazon.MediaTailor.Model.ConcurrentExecutorConfiguration();
            List<Amazon.MediaTailor.Model.FunctionRef> requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_FunctionList = null;
            if (cmdletContext.ConcurrentExecutorConfiguration_FunctionList != null)
            {
                requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_FunctionList = cmdletContext.ConcurrentExecutorConfiguration_FunctionList;
            }
            if (requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_FunctionList != null)
            {
                request.ConcurrentExecutorConfiguration.FunctionList = requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_FunctionList;
                requestConcurrentExecutorConfigurationIsNull = false;
            }
            System.Int32? requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_MaxConcurrency = null;
            if (cmdletContext.ConcurrentExecutorConfiguration_MaxConcurrency != null)
            {
                requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_MaxConcurrency = cmdletContext.ConcurrentExecutorConfiguration_MaxConcurrency.Value;
            }
            if (requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_MaxConcurrency != null)
            {
                request.ConcurrentExecutorConfiguration.MaxConcurrency = requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_MaxConcurrency.Value;
                requestConcurrentExecutorConfigurationIsNull = false;
            }
            Dictionary<System.String, System.String> requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_Output = null;
            if (cmdletContext.ConcurrentExecutorConfiguration_Output != null)
            {
                requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_Output = cmdletContext.ConcurrentExecutorConfiguration_Output;
            }
            if (requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_Output != null)
            {
                request.ConcurrentExecutorConfiguration.Output = requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_Output;
                requestConcurrentExecutorConfigurationIsNull = false;
            }
            Amazon.MediaTailor.RuntimeType requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_Runtime = null;
            if (cmdletContext.ConcurrentExecutorConfiguration_Runtime != null)
            {
                requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_Runtime = cmdletContext.ConcurrentExecutorConfiguration_Runtime;
            }
            if (requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_Runtime != null)
            {
                request.ConcurrentExecutorConfiguration.Runtime = requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_Runtime;
                requestConcurrentExecutorConfigurationIsNull = false;
            }
            System.Int32? requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_TimeoutMillisecond = null;
            if (cmdletContext.ConcurrentExecutorConfiguration_TimeoutMillisecond != null)
            {
                requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_TimeoutMillisecond = cmdletContext.ConcurrentExecutorConfiguration_TimeoutMillisecond.Value;
            }
            if (requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_TimeoutMillisecond != null)
            {
                request.ConcurrentExecutorConfiguration.TimeoutMilliseconds = requestConcurrentExecutorConfiguration_concurrentExecutorConfiguration_TimeoutMillisecond.Value;
                requestConcurrentExecutorConfigurationIsNull = false;
            }
             // determine if request.ConcurrentExecutorConfiguration should be set to null
            if (requestConcurrentExecutorConfigurationIsNull)
            {
                request.ConcurrentExecutorConfiguration = null;
            }
            
             // populate CustomOutputConfiguration
            var requestCustomOutputConfigurationIsNull = true;
            request.CustomOutputConfiguration = new Amazon.MediaTailor.Model.CustomOutputConfiguration();
            Dictionary<System.String, System.String> requestCustomOutputConfiguration_customOutputConfiguration_Output = null;
            if (cmdletContext.CustomOutputConfiguration_Output != null)
            {
                requestCustomOutputConfiguration_customOutputConfiguration_Output = cmdletContext.CustomOutputConfiguration_Output;
            }
            if (requestCustomOutputConfiguration_customOutputConfiguration_Output != null)
            {
                request.CustomOutputConfiguration.Output = requestCustomOutputConfiguration_customOutputConfiguration_Output;
                requestCustomOutputConfigurationIsNull = false;
            }
            Amazon.MediaTailor.RuntimeType requestCustomOutputConfiguration_customOutputConfiguration_Runtime = null;
            if (cmdletContext.CustomOutputConfiguration_Runtime != null)
            {
                requestCustomOutputConfiguration_customOutputConfiguration_Runtime = cmdletContext.CustomOutputConfiguration_Runtime;
            }
            if (requestCustomOutputConfiguration_customOutputConfiguration_Runtime != null)
            {
                request.CustomOutputConfiguration.Runtime = requestCustomOutputConfiguration_customOutputConfiguration_Runtime;
                requestCustomOutputConfigurationIsNull = false;
            }
             // determine if request.CustomOutputConfiguration should be set to null
            if (requestCustomOutputConfigurationIsNull)
            {
                request.CustomOutputConfiguration = null;
            }
            
             // populate DashNodeProcessorConfiguration
            var requestDashNodeProcessorConfigurationIsNull = true;
            request.DashNodeProcessorConfiguration = new Amazon.MediaTailor.Model.DashNodeProcessorConfiguration();
            List<System.String> requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_NodeFilter = null;
            if (cmdletContext.DashNodeProcessorConfiguration_NodeFilter != null)
            {
                requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_NodeFilter = cmdletContext.DashNodeProcessorConfiguration_NodeFilter;
            }
            if (requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_NodeFilter != null)
            {
                request.DashNodeProcessorConfiguration.NodeFilter = requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_NodeFilter;
                requestDashNodeProcessorConfigurationIsNull = false;
            }
            Dictionary<System.String, System.String> requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_Output = null;
            if (cmdletContext.DashNodeProcessorConfiguration_Output != null)
            {
                requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_Output = cmdletContext.DashNodeProcessorConfiguration_Output;
            }
            if (requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_Output != null)
            {
                request.DashNodeProcessorConfiguration.Output = requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_Output;
                requestDashNodeProcessorConfigurationIsNull = false;
            }
            System.String requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_RunCondition = null;
            if (cmdletContext.DashNodeProcessorConfiguration_RunCondition != null)
            {
                requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_RunCondition = cmdletContext.DashNodeProcessorConfiguration_RunCondition;
            }
            if (requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_RunCondition != null)
            {
                request.DashNodeProcessorConfiguration.RunCondition = requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_RunCondition;
                requestDashNodeProcessorConfigurationIsNull = false;
            }
            Amazon.MediaTailor.RuntimeType requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_Runtime = null;
            if (cmdletContext.DashNodeProcessorConfiguration_Runtime != null)
            {
                requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_Runtime = cmdletContext.DashNodeProcessorConfiguration_Runtime;
            }
            if (requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_Runtime != null)
            {
                request.DashNodeProcessorConfiguration.Runtime = requestDashNodeProcessorConfiguration_dashNodeProcessorConfiguration_Runtime;
                requestDashNodeProcessorConfigurationIsNull = false;
            }
             // determine if request.DashNodeProcessorConfiguration should be set to null
            if (requestDashNodeProcessorConfigurationIsNull)
            {
                request.DashNodeProcessorConfiguration = null;
            }
            if (cmdletContext.Description != null)
            {
                request.Description = cmdletContext.Description;
            }
            if (cmdletContext.FunctionId != null)
            {
                request.FunctionId = cmdletContext.FunctionId;
            }
            if (cmdletContext.FunctionType != null)
            {
                request.FunctionType = cmdletContext.FunctionType;
            }
            
             // populate HlsTagProcessorConfiguration
            var requestHlsTagProcessorConfigurationIsNull = true;
            request.HlsTagProcessorConfiguration = new Amazon.MediaTailor.Model.HlsTagProcessorConfiguration();
            Dictionary<System.String, System.String> requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_Output = null;
            if (cmdletContext.HlsTagProcessorConfiguration_Output != null)
            {
                requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_Output = cmdletContext.HlsTagProcessorConfiguration_Output;
            }
            if (requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_Output != null)
            {
                request.HlsTagProcessorConfiguration.Output = requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_Output;
                requestHlsTagProcessorConfigurationIsNull = false;
            }
            System.String requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_RunCondition = null;
            if (cmdletContext.HlsTagProcessorConfiguration_RunCondition != null)
            {
                requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_RunCondition = cmdletContext.HlsTagProcessorConfiguration_RunCondition;
            }
            if (requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_RunCondition != null)
            {
                request.HlsTagProcessorConfiguration.RunCondition = requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_RunCondition;
                requestHlsTagProcessorConfigurationIsNull = false;
            }
            Amazon.MediaTailor.RuntimeType requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_Runtime = null;
            if (cmdletContext.HlsTagProcessorConfiguration_Runtime != null)
            {
                requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_Runtime = cmdletContext.HlsTagProcessorConfiguration_Runtime;
            }
            if (requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_Runtime != null)
            {
                request.HlsTagProcessorConfiguration.Runtime = requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_Runtime;
                requestHlsTagProcessorConfigurationIsNull = false;
            }
            List<System.String> requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_TagFilter = null;
            if (cmdletContext.HlsTagProcessorConfiguration_TagFilter != null)
            {
                requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_TagFilter = cmdletContext.HlsTagProcessorConfiguration_TagFilter;
            }
            if (requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_TagFilter != null)
            {
                request.HlsTagProcessorConfiguration.TagFilter = requestHlsTagProcessorConfiguration_hlsTagProcessorConfiguration_TagFilter;
                requestHlsTagProcessorConfigurationIsNull = false;
            }
             // determine if request.HlsTagProcessorConfiguration should be set to null
            if (requestHlsTagProcessorConfigurationIsNull)
            {
                request.HlsTagProcessorConfiguration = null;
            }
            
             // populate HttpRequestConfiguration
            var requestHttpRequestConfigurationIsNull = true;
            request.HttpRequestConfiguration = new Amazon.MediaTailor.Model.HttpRequestConfiguration();
            System.String requestHttpRequestConfiguration_httpRequestConfiguration_Body = null;
            if (cmdletContext.HttpRequestConfiguration_Body != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Body = cmdletContext.HttpRequestConfiguration_Body;
            }
            if (requestHttpRequestConfiguration_httpRequestConfiguration_Body != null)
            {
                request.HttpRequestConfiguration.Body = requestHttpRequestConfiguration_httpRequestConfiguration_Body;
                requestHttpRequestConfigurationIsNull = false;
            }
            Dictionary<System.String, System.String> requestHttpRequestConfiguration_httpRequestConfiguration_Header = null;
            if (cmdletContext.HttpRequestConfiguration_Header != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Header = cmdletContext.HttpRequestConfiguration_Header;
            }
            if (requestHttpRequestConfiguration_httpRequestConfiguration_Header != null)
            {
                request.HttpRequestConfiguration.Headers = requestHttpRequestConfiguration_httpRequestConfiguration_Header;
                requestHttpRequestConfigurationIsNull = false;
            }
            Amazon.MediaTailor.MethodType requestHttpRequestConfiguration_httpRequestConfiguration_MethodType = null;
            if (cmdletContext.HttpRequestConfiguration_MethodType != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_MethodType = cmdletContext.HttpRequestConfiguration_MethodType;
            }
            if (requestHttpRequestConfiguration_httpRequestConfiguration_MethodType != null)
            {
                request.HttpRequestConfiguration.MethodType = requestHttpRequestConfiguration_httpRequestConfiguration_MethodType;
                requestHttpRequestConfigurationIsNull = false;
            }
            Dictionary<System.String, System.String> requestHttpRequestConfiguration_httpRequestConfiguration_Output = null;
            if (cmdletContext.HttpRequestConfiguration_Output != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Output = cmdletContext.HttpRequestConfiguration_Output;
            }
            if (requestHttpRequestConfiguration_httpRequestConfiguration_Output != null)
            {
                request.HttpRequestConfiguration.Output = requestHttpRequestConfiguration_httpRequestConfiguration_Output;
                requestHttpRequestConfigurationIsNull = false;
            }
            System.Int32? requestHttpRequestConfiguration_httpRequestConfiguration_RequestTimeoutMillisecond = null;
            if (cmdletContext.HttpRequestConfiguration_RequestTimeoutMillisecond != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_RequestTimeoutMillisecond = cmdletContext.HttpRequestConfiguration_RequestTimeoutMillisecond.Value;
            }
            if (requestHttpRequestConfiguration_httpRequestConfiguration_RequestTimeoutMillisecond != null)
            {
                request.HttpRequestConfiguration.RequestTimeoutMilliseconds = requestHttpRequestConfiguration_httpRequestConfiguration_RequestTimeoutMillisecond.Value;
                requestHttpRequestConfigurationIsNull = false;
            }
            Amazon.MediaTailor.RuntimeType requestHttpRequestConfiguration_httpRequestConfiguration_Runtime = null;
            if (cmdletContext.HttpRequestConfiguration_Runtime != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Runtime = cmdletContext.HttpRequestConfiguration_Runtime;
            }
            if (requestHttpRequestConfiguration_httpRequestConfiguration_Runtime != null)
            {
                request.HttpRequestConfiguration.Runtime = requestHttpRequestConfiguration_httpRequestConfiguration_Runtime;
                requestHttpRequestConfigurationIsNull = false;
            }
            System.String requestHttpRequestConfiguration_httpRequestConfiguration_Url = null;
            if (cmdletContext.HttpRequestConfiguration_Url != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Url = cmdletContext.HttpRequestConfiguration_Url;
            }
            if (requestHttpRequestConfiguration_httpRequestConfiguration_Url != null)
            {
                request.HttpRequestConfiguration.Url = requestHttpRequestConfiguration_httpRequestConfiguration_Url;
                requestHttpRequestConfigurationIsNull = false;
            }
            Amazon.MediaTailor.Model.HttpRequestCacheConfiguration requestHttpRequestConfiguration_httpRequestConfiguration_Cache = null;
            
             // populate Cache
            var requestHttpRequestConfiguration_httpRequestConfiguration_CacheIsNull = true;
            requestHttpRequestConfiguration_httpRequestConfiguration_Cache = new Amazon.MediaTailor.Model.HttpRequestCacheConfiguration();
            System.String requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_Key = null;
            if (cmdletContext.HttpRequestConfiguration_Cache_Key != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_Key = cmdletContext.HttpRequestConfiguration_Cache_Key;
            }
            if (requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_Key != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Cache.Key = requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_Key;
                requestHttpRequestConfiguration_httpRequestConfiguration_CacheIsNull = false;
            }
            System.Int32? requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_TtlMaximumSecond = null;
            if (cmdletContext.HttpRequestConfiguration_Cache_TtlMaximumSecond != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_TtlMaximumSecond = cmdletContext.HttpRequestConfiguration_Cache_TtlMaximumSecond.Value;
            }
            if (requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_TtlMaximumSecond != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Cache.TtlMaximumSeconds = requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_TtlMaximumSecond.Value;
                requestHttpRequestConfiguration_httpRequestConfiguration_CacheIsNull = false;
            }
            System.Int32? requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_TtlMinimumSecond = null;
            if (cmdletContext.HttpRequestConfiguration_Cache_TtlMinimumSecond != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_TtlMinimumSecond = cmdletContext.HttpRequestConfiguration_Cache_TtlMinimumSecond.Value;
            }
            if (requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_TtlMinimumSecond != null)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Cache.TtlMinimumSeconds = requestHttpRequestConfiguration_httpRequestConfiguration_Cache_httpRequestConfiguration_Cache_TtlMinimumSecond.Value;
                requestHttpRequestConfiguration_httpRequestConfiguration_CacheIsNull = false;
            }
             // determine if requestHttpRequestConfiguration_httpRequestConfiguration_Cache should be set to null
            if (requestHttpRequestConfiguration_httpRequestConfiguration_CacheIsNull)
            {
                requestHttpRequestConfiguration_httpRequestConfiguration_Cache = null;
            }
            if (requestHttpRequestConfiguration_httpRequestConfiguration_Cache != null)
            {
                request.HttpRequestConfiguration.Cache = requestHttpRequestConfiguration_httpRequestConfiguration_Cache;
                requestHttpRequestConfigurationIsNull = false;
            }
             // determine if request.HttpRequestConfiguration should be set to null
            if (requestHttpRequestConfigurationIsNull)
            {
                request.HttpRequestConfiguration = null;
            }
            
             // populate SequentialExecutorConfiguration
            var requestSequentialExecutorConfigurationIsNull = true;
            request.SequentialExecutorConfiguration = new Amazon.MediaTailor.Model.SequentialExecutorConfiguration();
            List<Amazon.MediaTailor.Model.FunctionRef> requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_FunctionList = null;
            if (cmdletContext.SequentialExecutorConfiguration_FunctionList != null)
            {
                requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_FunctionList = cmdletContext.SequentialExecutorConfiguration_FunctionList;
            }
            if (requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_FunctionList != null)
            {
                request.SequentialExecutorConfiguration.FunctionList = requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_FunctionList;
                requestSequentialExecutorConfigurationIsNull = false;
            }
            Dictionary<System.String, System.String> requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_Output = null;
            if (cmdletContext.SequentialExecutorConfiguration_Output != null)
            {
                requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_Output = cmdletContext.SequentialExecutorConfiguration_Output;
            }
            if (requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_Output != null)
            {
                request.SequentialExecutorConfiguration.Output = requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_Output;
                requestSequentialExecutorConfigurationIsNull = false;
            }
            Amazon.MediaTailor.RuntimeType requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_Runtime = null;
            if (cmdletContext.SequentialExecutorConfiguration_Runtime != null)
            {
                requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_Runtime = cmdletContext.SequentialExecutorConfiguration_Runtime;
            }
            if (requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_Runtime != null)
            {
                request.SequentialExecutorConfiguration.Runtime = requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_Runtime;
                requestSequentialExecutorConfigurationIsNull = false;
            }
            System.Int32? requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_TimeoutMillisecond = null;
            if (cmdletContext.SequentialExecutorConfiguration_TimeoutMillisecond != null)
            {
                requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_TimeoutMillisecond = cmdletContext.SequentialExecutorConfiguration_TimeoutMillisecond.Value;
            }
            if (requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_TimeoutMillisecond != null)
            {
                request.SequentialExecutorConfiguration.TimeoutMilliseconds = requestSequentialExecutorConfiguration_sequentialExecutorConfiguration_TimeoutMillisecond.Value;
                requestSequentialExecutorConfigurationIsNull = false;
            }
             // determine if request.SequentialExecutorConfiguration should be set to null
            if (requestSequentialExecutorConfigurationIsNull)
            {
                request.SequentialExecutorConfiguration = null;
            }
            if (cmdletContext.Tag != null)
            {
                request.Tags = cmdletContext.Tag;
            }
            
             // populate VastRequestConfiguration
            var requestVastRequestConfigurationIsNull = true;
            request.VastRequestConfiguration = new Amazon.MediaTailor.Model.VastRequestConfiguration();
            System.String requestVastRequestConfiguration_vastRequestConfiguration_Body = null;
            if (cmdletContext.VastRequestConfiguration_Body != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Body = cmdletContext.VastRequestConfiguration_Body;
            }
            if (requestVastRequestConfiguration_vastRequestConfiguration_Body != null)
            {
                request.VastRequestConfiguration.Body = requestVastRequestConfiguration_vastRequestConfiguration_Body;
                requestVastRequestConfigurationIsNull = false;
            }
            Dictionary<System.String, System.String> requestVastRequestConfiguration_vastRequestConfiguration_Header = null;
            if (cmdletContext.VastRequestConfiguration_Header != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Header = cmdletContext.VastRequestConfiguration_Header;
            }
            if (requestVastRequestConfiguration_vastRequestConfiguration_Header != null)
            {
                request.VastRequestConfiguration.Headers = requestVastRequestConfiguration_vastRequestConfiguration_Header;
                requestVastRequestConfigurationIsNull = false;
            }
            Amazon.MediaTailor.MethodType requestVastRequestConfiguration_vastRequestConfiguration_MethodType = null;
            if (cmdletContext.VastRequestConfiguration_MethodType != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_MethodType = cmdletContext.VastRequestConfiguration_MethodType;
            }
            if (requestVastRequestConfiguration_vastRequestConfiguration_MethodType != null)
            {
                request.VastRequestConfiguration.MethodType = requestVastRequestConfiguration_vastRequestConfiguration_MethodType;
                requestVastRequestConfigurationIsNull = false;
            }
            Dictionary<System.String, System.String> requestVastRequestConfiguration_vastRequestConfiguration_Output = null;
            if (cmdletContext.VastRequestConfiguration_Output != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Output = cmdletContext.VastRequestConfiguration_Output;
            }
            if (requestVastRequestConfiguration_vastRequestConfiguration_Output != null)
            {
                request.VastRequestConfiguration.Output = requestVastRequestConfiguration_vastRequestConfiguration_Output;
                requestVastRequestConfigurationIsNull = false;
            }
            System.Int32? requestVastRequestConfiguration_vastRequestConfiguration_RequestTimeoutMillisecond = null;
            if (cmdletContext.VastRequestConfiguration_RequestTimeoutMillisecond != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_RequestTimeoutMillisecond = cmdletContext.VastRequestConfiguration_RequestTimeoutMillisecond.Value;
            }
            if (requestVastRequestConfiguration_vastRequestConfiguration_RequestTimeoutMillisecond != null)
            {
                request.VastRequestConfiguration.RequestTimeoutMilliseconds = requestVastRequestConfiguration_vastRequestConfiguration_RequestTimeoutMillisecond.Value;
                requestVastRequestConfigurationIsNull = false;
            }
            Amazon.MediaTailor.RuntimeType requestVastRequestConfiguration_vastRequestConfiguration_Runtime = null;
            if (cmdletContext.VastRequestConfiguration_Runtime != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Runtime = cmdletContext.VastRequestConfiguration_Runtime;
            }
            if (requestVastRequestConfiguration_vastRequestConfiguration_Runtime != null)
            {
                request.VastRequestConfiguration.Runtime = requestVastRequestConfiguration_vastRequestConfiguration_Runtime;
                requestVastRequestConfigurationIsNull = false;
            }
            System.String requestVastRequestConfiguration_vastRequestConfiguration_Url = null;
            if (cmdletContext.VastRequestConfiguration_Url != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Url = cmdletContext.VastRequestConfiguration_Url;
            }
            if (requestVastRequestConfiguration_vastRequestConfiguration_Url != null)
            {
                request.VastRequestConfiguration.Url = requestVastRequestConfiguration_vastRequestConfiguration_Url;
                requestVastRequestConfigurationIsNull = false;
            }
            Amazon.MediaTailor.Model.HttpRequestCacheConfiguration requestVastRequestConfiguration_vastRequestConfiguration_Cache = null;
            
             // populate Cache
            var requestVastRequestConfiguration_vastRequestConfiguration_CacheIsNull = true;
            requestVastRequestConfiguration_vastRequestConfiguration_Cache = new Amazon.MediaTailor.Model.HttpRequestCacheConfiguration();
            System.String requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_Key = null;
            if (cmdletContext.VastRequestConfiguration_Cache_Key != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_Key = cmdletContext.VastRequestConfiguration_Cache_Key;
            }
            if (requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_Key != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Cache.Key = requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_Key;
                requestVastRequestConfiguration_vastRequestConfiguration_CacheIsNull = false;
            }
            System.Int32? requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_TtlMaximumSecond = null;
            if (cmdletContext.VastRequestConfiguration_Cache_TtlMaximumSecond != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_TtlMaximumSecond = cmdletContext.VastRequestConfiguration_Cache_TtlMaximumSecond.Value;
            }
            if (requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_TtlMaximumSecond != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Cache.TtlMaximumSeconds = requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_TtlMaximumSecond.Value;
                requestVastRequestConfiguration_vastRequestConfiguration_CacheIsNull = false;
            }
            System.Int32? requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_TtlMinimumSecond = null;
            if (cmdletContext.VastRequestConfiguration_Cache_TtlMinimumSecond != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_TtlMinimumSecond = cmdletContext.VastRequestConfiguration_Cache_TtlMinimumSecond.Value;
            }
            if (requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_TtlMinimumSecond != null)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Cache.TtlMinimumSeconds = requestVastRequestConfiguration_vastRequestConfiguration_Cache_vastRequestConfiguration_Cache_TtlMinimumSecond.Value;
                requestVastRequestConfiguration_vastRequestConfiguration_CacheIsNull = false;
            }
             // determine if requestVastRequestConfiguration_vastRequestConfiguration_Cache should be set to null
            if (requestVastRequestConfiguration_vastRequestConfiguration_CacheIsNull)
            {
                requestVastRequestConfiguration_vastRequestConfiguration_Cache = null;
            }
            if (requestVastRequestConfiguration_vastRequestConfiguration_Cache != null)
            {
                request.VastRequestConfiguration.Cache = requestVastRequestConfiguration_vastRequestConfiguration_Cache;
                requestVastRequestConfigurationIsNull = false;
            }
             // determine if request.VastRequestConfiguration should be set to null
            if (requestVastRequestConfigurationIsNull)
            {
                request.VastRequestConfiguration = null;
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
        
        private Amazon.MediaTailor.Model.PutFunctionResponse CallAWSServiceOperation(IAmazonMediaTailor client, Amazon.MediaTailor.Model.PutFunctionRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS MediaTailor", "PutFunction");
            try
            {
                return client.PutFunctionAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public System.String AwsServiceRequestConfiguration_Body { get; set; }
            public System.String AwsServiceRequestConfiguration_Cache_Key { get; set; }
            public System.Int32? AwsServiceRequestConfiguration_Cache_TtlMaximumSecond { get; set; }
            public System.Int32? AwsServiceRequestConfiguration_Cache_TtlMinimumSecond { get; set; }
            public Dictionary<System.String, System.String> AwsServiceRequestConfiguration_Header { get; set; }
            public Amazon.MediaTailor.MethodType AwsServiceRequestConfiguration_MethodType { get; set; }
            public Dictionary<System.String, System.String> AwsServiceRequestConfiguration_Output { get; set; }
            public System.Int32? AwsServiceRequestConfiguration_RequestTimeoutMillisecond { get; set; }
            public Amazon.MediaTailor.RuntimeType AwsServiceRequestConfiguration_Runtime { get; set; }
            public System.String AwsServiceRequestConfiguration_TargetRegion { get; set; }
            public System.String AwsServiceRequestConfiguration_TargetService { get; set; }
            public System.String AwsServiceRequestConfiguration_Url { get; set; }
            public List<Amazon.MediaTailor.Model.FunctionRef> ConcurrentExecutorConfiguration_FunctionList { get; set; }
            public System.Int32? ConcurrentExecutorConfiguration_MaxConcurrency { get; set; }
            public Dictionary<System.String, System.String> ConcurrentExecutorConfiguration_Output { get; set; }
            public Amazon.MediaTailor.RuntimeType ConcurrentExecutorConfiguration_Runtime { get; set; }
            public System.Int32? ConcurrentExecutorConfiguration_TimeoutMillisecond { get; set; }
            public Dictionary<System.String, System.String> CustomOutputConfiguration_Output { get; set; }
            public Amazon.MediaTailor.RuntimeType CustomOutputConfiguration_Runtime { get; set; }
            public List<System.String> DashNodeProcessorConfiguration_NodeFilter { get; set; }
            public Dictionary<System.String, System.String> DashNodeProcessorConfiguration_Output { get; set; }
            public System.String DashNodeProcessorConfiguration_RunCondition { get; set; }
            public Amazon.MediaTailor.RuntimeType DashNodeProcessorConfiguration_Runtime { get; set; }
            public System.String Description { get; set; }
            public System.String FunctionId { get; set; }
            public Amazon.MediaTailor.FunctionType FunctionType { get; set; }
            public Dictionary<System.String, System.String> HlsTagProcessorConfiguration_Output { get; set; }
            public System.String HlsTagProcessorConfiguration_RunCondition { get; set; }
            public Amazon.MediaTailor.RuntimeType HlsTagProcessorConfiguration_Runtime { get; set; }
            public List<System.String> HlsTagProcessorConfiguration_TagFilter { get; set; }
            public System.String HttpRequestConfiguration_Body { get; set; }
            public System.String HttpRequestConfiguration_Cache_Key { get; set; }
            public System.Int32? HttpRequestConfiguration_Cache_TtlMaximumSecond { get; set; }
            public System.Int32? HttpRequestConfiguration_Cache_TtlMinimumSecond { get; set; }
            public Dictionary<System.String, System.String> HttpRequestConfiguration_Header { get; set; }
            public Amazon.MediaTailor.MethodType HttpRequestConfiguration_MethodType { get; set; }
            public Dictionary<System.String, System.String> HttpRequestConfiguration_Output { get; set; }
            public System.Int32? HttpRequestConfiguration_RequestTimeoutMillisecond { get; set; }
            public Amazon.MediaTailor.RuntimeType HttpRequestConfiguration_Runtime { get; set; }
            public System.String HttpRequestConfiguration_Url { get; set; }
            public List<Amazon.MediaTailor.Model.FunctionRef> SequentialExecutorConfiguration_FunctionList { get; set; }
            public Dictionary<System.String, System.String> SequentialExecutorConfiguration_Output { get; set; }
            public Amazon.MediaTailor.RuntimeType SequentialExecutorConfiguration_Runtime { get; set; }
            public System.Int32? SequentialExecutorConfiguration_TimeoutMillisecond { get; set; }
            public Dictionary<System.String, System.String> Tag { get; set; }
            public System.String VastRequestConfiguration_Body { get; set; }
            public System.String VastRequestConfiguration_Cache_Key { get; set; }
            public System.Int32? VastRequestConfiguration_Cache_TtlMaximumSecond { get; set; }
            public System.Int32? VastRequestConfiguration_Cache_TtlMinimumSecond { get; set; }
            public Dictionary<System.String, System.String> VastRequestConfiguration_Header { get; set; }
            public Amazon.MediaTailor.MethodType VastRequestConfiguration_MethodType { get; set; }
            public Dictionary<System.String, System.String> VastRequestConfiguration_Output { get; set; }
            public System.Int32? VastRequestConfiguration_RequestTimeoutMillisecond { get; set; }
            public Amazon.MediaTailor.RuntimeType VastRequestConfiguration_Runtime { get; set; }
            public System.String VastRequestConfiguration_Url { get; set; }
            public System.Func<Amazon.MediaTailor.Model.PutFunctionResponse, WriteEMTFunctionCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
