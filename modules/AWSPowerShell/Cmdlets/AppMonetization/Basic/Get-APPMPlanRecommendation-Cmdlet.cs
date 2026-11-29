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
using Amazon.AppMonetization;
using Amazon.AppMonetization.Model;

#pragma warning disable CS0618, CS0612
namespace Amazon.PowerShell.Cmdlets.APPM
{
    /// <summary>
    /// Returns a recommended pricing model and plan set for an app, calculated from the billable
    /// actions, costs, customer types, alternatives and preferences in the request. Built
    /// to be called by an agent working with the developer: most inputs are estimates the
    /// agent gathers from the app's code and from the developer (who the users are, what
    /// an action saves them, what it costs to serve), and each optional member's documentation
    /// says what its absence means, so send only the inputs you have a basis for. Stateless:
    /// nothing is stored, no app is required, and repeating a request returns the same recommendation
    /// unless the service has been updated in between. Every response carries the rendered
    /// texts summary and details. Smallest call (MEDIUM confidence): {"segment":"CONSUMER","appType":"DAILY_WORKFLOW","actions":[{"unitCost":0.02,"typicalMonthlyUsage":30,"valuePerUse":0.40}]}.
    /// </summary>
    [Cmdlet("Get", "APPMPlanRecommendation")]
    [OutputType("Amazon.AppMonetization.Model.GetPlanRecommendationResponse")]
    [AWSCmdlet("Calls the AWS App Monetization GetPlanRecommendation API operation.", Operation = new[] {"GetPlanRecommendation"}, SelectReturnType = typeof(Amazon.AppMonetization.Model.GetPlanRecommendationResponse))]
    [AWSCmdletOutput("Amazon.AppMonetization.Model.GetPlanRecommendationResponse",
        "This cmdlet returns an Amazon.AppMonetization.Model.GetPlanRecommendationResponse object containing multiple properties."
    )]
    public partial class GetAPPMPlanRecommendationCmdlet : AmazonAppMonetizationClientCmdlet, IExecutor
    {
        
        protected override bool IsGeneratedCmdlet { get; set; } = true;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        
        #region Parameter Action
        /// <summary>
        /// <para>
        /// The things that your app charges for, each with
        /// its cost to serve, typical usage, and value to a customer. Names must be unique. Give
        /// a value basis (`minutesSaved`, `moneySaved` or `valuePerUse`, one per action) on every
        /// action or on none: when no action has a value basis and there is no experiential estimate
        /// (see `valueKind`), the price is based on cost (and comparables, if opted in, or `planOptions.publishedPrice`)
        /// and the confidence is LOW. Give `unitCost` on every action or on none.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowEmptyCollection]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [Alias("Actions")]
        public Amazon.AppMonetization.Model.BillableAction[] Action { get; set; }
        #endregion
        
        #region Parameter PlanOptions_PublishedPrice_Amount
        /// <summary>
        /// <para>
        /// The price amount.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PlanOptions_PublishedPrice_Amount { get; set; }
        #endregion
        
        #region Parameter PlanOptions_AnnualPlanInclusion
        /// <summary>
        /// <para>
        /// Whether to add an annual plan (`Annual`).
        /// Absent: it is added when a subscription (FLAT or TIERED) is recommended, without changing
        /// the pricing model, unless every action is used less than once a month on average (`typicalMonthlyUsage`
        /// below 1). INCLUDE adds it at any usage and, when the request sends no `pricingModelPreference`,
        /// also limits the choice to subscriptions; INCLUDE with a PER_USE or PER_USE_SPLIT preference
        /// is rejected. EXCLUDE leaves it out.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.PlanInclusion")]
        public Amazon.AppMonetization.PlanInclusion PlanOptions_AnnualPlanInclusion { get; set; }
        #endregion
        
        #region Parameter AppName
        /// <summary>
        /// <para>
        /// Display name of the app, used in the rendered
        /// text. Absent: `your app`.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String AppName { get; set; }
        #endregion
        
        #region Parameter Features_AppScore
        /// <summary>
        /// <para>
        /// This app's score on each characteristic, from
        /// 0 to 1 against the best in class.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Features_AppScores")]
        public System.Collections.Hashtable Features_AppScore { get; set; }
        #endregion
        
        #region Parameter AppType
        /// <summary>
        /// <para>
        /// Kind of app. It sets the service's usage and value
        /// benchmarks for this kind of app.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.AppMonetization.PlanRecommendationAppType")]
        public Amazon.AppMonetization.PlanRecommendationAppType AppType { get; set; }
        #endregion
        
        #region Parameter Alternatives_Comparable
        /// <summary>
        /// <para>
        /// Comparable apps, each read from its public
        /// pricing page, used only when `comparablesOptIn` is OPTED_IN. Each usable one becomes
        /// an alternative customers weigh against the app. At most 5 are used, best quality first;
        /// the rest, and any that cannot be used, are returned in `alternatives.comparablesDropped`
        /// with the reason. With OPTED_OUT they are still validated, but not used and not listed
        /// there. Absent: no comparables.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Alternatives_Comparables")]
        public Amazon.AppMonetization.Model.Comparable[] Alternatives_Comparable { get; set; }
        #endregion
        
        #region Parameter Alternatives_ComparablesOptIn
        /// <summary>
        /// <para>
        /// The developer's explicit answer to whether
        /// comparable apps' public prices may be used. Required when `comparables` is sent. Absent
        /// otherwise: OPTED_OUT. Never inferred as OPTED_IN.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.ComparablesOptIn")]
        public Amazon.AppMonetization.ComparablesOptIn Alternatives_ComparablesOptIn { get; set; }
        #endregion
        
        #region Parameter PlanOptions_CreditPackInclusion
        /// <summary>
        /// <para>
        /// Whether to add one-time credit packs
        /// alongside the plans, the response's `creditPacks`. Absent: EXCLUDE. INCLUDE is allowed
        /// with every pricing model, per-use included.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.PlanInclusion")]
        public Amazon.AppMonetization.PlanInclusion PlanOptions_CreditPackInclusion { get; set; }
        #endregion
        
        #region Parameter PlanOptions_PublishedPrice_CurrencyCode
        /// <summary>
        /// <para>
        /// The currency of the price. USD only: another
        /// currencyCode is rejected.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String PlanOptions_PublishedPrice_CurrencyCode { get; set; }
        #endregion
        
        #region Parameter Context_CustomerTypeDescription
        /// <summary>
        /// <para>
        /// One line on who each customer
        /// type is, by `market.customerTypes` name. Absent for a type: only its name is shown.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Context_CustomerTypeDescriptions")]
        public System.Collections.Hashtable Context_CustomerTypeDescription { get; set; }
        #endregion
        
        #region Parameter Market_CustomerType
        /// <summary>
        /// <para>
        /// The types of customer who use the app, from
        /// one to three, each with its share of users and how its usage and value per use differ
        /// from an ordinary user. Absent: one ordinary type.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Market_CustomerTypes")]
        public Amazon.AppMonetization.Model.CustomerType[] Market_CustomerType { get; set; }
        #endregion
        
        #region Parameter Market_ExpectedUser
        /// <summary>
        /// <para>
        /// Market size: the number of potential customers,
        /// meaning people who have the problem the app solves and would consider paying for a
        /// tool to solve it. Paying users are this number times the modeled paying share. Do
        /// not count installs, sign-ups or people who would only try the app. It changes paying
        /// users, cost to serve and the verdict, and the price only when fixed cost per paying
        /// user decides it. Defaults to the service's pre-launch benchmark.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Market_ExpectedUsers")]
        public System.Int64? Market_ExpectedUser { get; set; }
        #endregion
        
        #region Parameter Context_ExpectedUsersBasis
        /// <summary>
        /// <para>
        /// Where `market.expectedUsers` came from.
        /// Absent: the rendered text labels it a rough guess from the app's category.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Context_ExpectedUsersBasis { get; set; }
        #endregion
        
        #region Parameter Costs_FixedMonthlyCost
        /// <summary>
        /// <para>
        /// Fixed monthly cost to run the app in
        /// USD, including non-AWS fixed costs. Defaults to 0. It raises break-even (fixed cost
        /// per payer, with `market.expectedUsers`), so it can change the verdict and the price.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Costs_FixedMonthlyCost { get; set; }
        #endregion
        
        #region Parameter Market_CheckoutDropOff_Flat
        /// <summary>
        /// <para>
        /// Share of buyers who start a checkout for a flat plan
        /// but don't finish. In [0, 1); 1 is rejected. Absent: the service's benchmark for that
        /// pricing model.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Market_CheckoutDropOff_Flat { get; set; }
        #endregion
        
        #region Parameter Market_CheckoutDropOff_FreePlan
        /// <summary>
        /// <para>
        /// Share of buyers who start signing up for a Free
        /// plan but don't finish. In [0, 1); 1 is rejected. Absent: the service's benchmark for
        /// that pricing model.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Market_CheckoutDropOff_FreePlan { get; set; }
        #endregion
        
        #region Parameter PlanOptions_FreeTierInclusion
        /// <summary>
        /// <para>
        /// Whether to include a Free plan. Absent:
        /// the segment's default, which considers a Free plan for CONSUMER and PROSUMER and not
        /// for ENTERPRISE; with a `pricingModelPreference`, a Free plan is considered only for
        /// TIERED. INCLUDE with no `pricingModelPreference` limits the choice to TIERED; INCLUDE
        /// with a PER_USE, PER_USE_SPLIT or FLAT preference is rejected. The response's `planOptions.freeTier`
        /// gives the outcome.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.PlanInclusion")]
        public Amazon.AppMonetization.PlanInclusion PlanOptions_FreeTierInclusion { get; set; }
        #endregion
        
        #region Parameter HourlyRate
        /// <summary>
        /// <para>
        /// What one hour of a customer's time is worth,
        /// in USD: the hourly rate of the person whose time the app saves. Required when any
        /// action has `minutesSaved`. There is no default. It is used only with `actions[].minutesSaved`:
        /// sent when no action has `minutesSaved`, or with `valueKind` EXPERIENTIAL, it is rejected.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? HourlyRate { get; set; }
        #endregion
        
        #region Parameter Costs_Margin
        /// <summary>
        /// <para>
        /// Margins the developer named, each in [0, 1). `costs.coverPrices`
        /// in the response shows the price that covers cost to serve at each margin above 0.
        /// The lowest margin also sets the lowest overage and credit-pack price per unit; order
        /// does not matter. With no value basis and no experiential estimate (see `valueKind`)
        /// the price is cost to serve at the lowest margin; omitted means a default margin of
        /// 0, labelled as a default, which prices at cost, the same as `[0]`. Omitted, or only
        /// 0: `costs.coverPrices` in the response is empty.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Costs_Margins")]
        public System.Double[] Costs_Margin { get; set; }
        #endregion
        
        #region Parameter PlanOptions_MaxTierInclusion
        /// <summary>
        /// <para>
        /// Whether to include a Max plan for heavy
        /// users. On the default menu for CONSUMER and PROSUMER; for ENTERPRISE only when this
        /// is INCLUDE. Only with a value estimate: when no action has a value basis (`minutesSaved`,
        /// `moneySaved` or `valuePerUse`) and there is no experiential estimate (see `valueKind`),
        /// the price is cost-based and this is ignored, with no error: the response has no Max
        /// plan and no `planOptions.maxTier` outcome. A Max plan goes with a TIERED or FLAT model,
        /// never PER_USE or PER_USE_SPLIT: INCLUDE with a PER_USE or PER_USE_SPLIT preference
        /// is rejected, and a per-use model the service chooses has no Max plan. Absent, for
        /// CONSUMER and PROSUMER: a TIERED recommendation includes it unless it would clearly
        /// lower the modeled profit or almost no paying customer would move up to it; a FLAT
        /// one includes it only when it improves the recommendation. Absent, for ENTERPRISE:
        /// no Max plan. A TIERED Max is unlimited (`includedQuantity` 1,000,000,000 with NO_OVERAGE_THROTTLE)
        /// unless its buyers' usage would cost too much of the Max price; then it has an allowance
        /// and overage. A FLAT Max always has an allowance.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.PlanInclusion")]
        public Amazon.AppMonetization.PlanInclusion PlanOptions_MaxTierInclusion { get; set; }
        #endregion
        
        #region Parameter Context_NonAwsCostsNote
        /// <summary>
        /// <para>
        /// The developer's note on non-AWS costs.
        /// Absent: the rendered text says none were found (and names any `costs.unknown` items).
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Context_NonAwsCostsNote { get; set; }
        #endregion
        
        #region Parameter Alternatives_OutsideOption
        /// <summary>
        /// <para>
        /// What customers do today without any product,
        /// such as doing the task by hand. Each one is an alternative customers weigh against
        /// the app, at its `monthlyCost`. These are not products, so they need no `comparablesOptIn`.
        /// Absent: none.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Alternatives_OutsideOptions")]
        public Amazon.AppMonetization.Model.OutsideOption[] Alternatives_OutsideOption { get; set; }
        #endregion
        
        #region Parameter Market_MeasuredConversion_PayingUser
        /// <summary>
        /// <para>
        /// Users who pay. At most `users`.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Market_MeasuredConversion_PayingUsers")]
        public System.Int64? Market_MeasuredConversion_PayingUser { get; set; }
        #endregion
        
        #region Parameter Market_CheckoutDropOff_PerUse
        /// <summary>
        /// <para>
        /// Share of buyers who start a checkout for per-use
        /// pricing but don't finish. In [0, 1); 1 is rejected. Absent: the service's benchmark
        /// for that pricing model.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Market_CheckoutDropOff_PerUse { get; set; }
        #endregion
        
        #region Parameter PlanOptions_PlanPrice
        /// <summary>
        /// <para>
        /// Prices to evaluate instead of the recommended
        /// ones, one per plan. Each is evaluated against the same modeled demand and returned
        /// in `planOptions.evaluatedPlanPrices`, with the recommended plans and credit packs
        /// rebuilt at that price; the recommendation itself does not change. A `pro` price is
        /// evaluated with the Max plan as recommended; when that Max would sit too close to the
        /// `pro` price, Max is re-priced or left out, as the recommendation does when it moves
        /// Pro, and the rendered text says which. A `max` price in the same request does not
        /// change this, so a `pro` item is the same as for that `pro` price alone. A `max` price
        /// must be above Pro's price, and is evaluated with this request's `pro` price if it
        /// has one. Absent: none, and `planOptions.evaluatedPlanPrices` is empty.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("PlanOptions_PlanPrices")]
        public Amazon.AppMonetization.Model.PlanPrice[] PlanOptions_PlanPrice { get; set; }
        #endregion
        
        #region Parameter PlanOptions_PricingModelPreference
        /// <summary>
        /// <para>
        /// Pricing model to use instead of
        /// letting the service choose. `planOptions.preferenceOutcome` in the response says whether
        /// it was used. Absent: the service chooses (`preferenceOutcome` NOT_REQUESTED). PER_USE_SPLIT
        /// needs two or more actions. PER_USE or PER_USE_SPLIT with `freeTierInclusion`, `maxTierInclusion`
        /// or `annualPlanInclusion` INCLUDE is rejected, and so is FLAT with `freeTierInclusion`
        /// INCLUDE.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.PricingModel")]
        public Amazon.AppMonetization.PricingModel PlanOptions_PricingModelPreference { get; set; }
        #endregion
        
        #region Parameter Segment
        /// <summary>
        /// <para>
        /// Who buys the app.
        /// </para>
        /// </summary>
        #if !MODULAR
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        #else
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true, Mandatory = true)]
        [System.Management.Automation.AllowNull]
        #endif
        [Amazon.PowerShell.Common.AWSRequiredParameter]
        [AWSConstantClassSource("Amazon.AppMonetization.CustomerSegment")]
        public Amazon.AppMonetization.CustomerSegment Segment { get; set; }
        #endregion
        
        #region Parameter Costs_Source
        /// <summary>
        /// <para>
        /// Where the cost figures came from. Required when
        /// any `actions[].unitCost` is 0. Absent: NONE when no action has `unitCost`, ESTIMATE
        /// when every action has it. ACTUALS, LIVE and ESTIMATE need `unitCost` on every action.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.CostSource")]
        public Amazon.AppMonetization.CostSource Costs_Source { get; set; }
        #endregion
        
        #region Parameter Market_CheckoutDropOff_Tiered
        /// <summary>
        /// <para>
        /// Share of buyers who start a checkout for a tiered
        /// plan but don't finish. In [0, 1); 1 is rejected. Absent: the service's benchmark for
        /// that pricing model.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? Market_CheckoutDropOff_Tiered { get; set; }
        #endregion
        
        #region Parameter Costs_Unknown
        /// <summary>
        /// <para>
        /// Costs the developer knows exist but could not
        /// price, for example `email provider`. Omitted: the costs count as complete but unconfirmed,
        /// and the rendered text asks the developer to add any that are missing. Empty (`[]`):
        /// the developer confirmed there are no other costs. One or more items: the costs are
        /// incomplete, so `costs.status` in the response is INCOMPLETE and the confidence is
        /// LOW, and the rendered text names each item. With `source` NONE the items are only
        /// shown.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String[] Costs_Unknown { get; set; }
        #endregion
        
        #region Parameter Context_UsageSource
        /// <summary>
        /// <para>
        /// Whether each action's `typicalMonthlyUsage`
        /// is an estimate or was measured on a deployed app (the last 30 days' average per active
        /// user), by action name. Absent for an action: ESTIMATE.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Context_UsageSources")]
        public System.Collections.Hashtable Context_UsageSource { get; set; }
        #endregion
        
        #region Parameter Market_MeasuredConversion_User
        /// <summary>
        /// <para>
        /// Users of the app.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Market_MeasuredConversion_Users")]
        public System.Int64? Market_MeasuredConversion_User { get; set; }
        #endregion
        
        #region Parameter Context_ValueBasis
        /// <summary>
        /// <para>
        /// How the value figures (`minutesSaved`, `moneySaved`
        /// or `valuePerUse`, and `valueShare`) were worked out, for example "drafting a reply
        /// by hand takes about 10 minutes". Shown on the Value row of `summary`, and with the
        /// value inputs in `details`. Absent: not shown.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.String Context_ValueBasis { get; set; }
        #endregion
        
        #region Parameter ValueKind
        /// <summary>
        /// <para>
        /// What kind of value the app gives its users.
        /// Absent: PRODUCTIVITY. An experiential app has no time or money value, so with EXPERIENTIAL
        /// each of `actions[].minutesSaved`, `actions[].moneySaved`, `actions[].valuePerUse`,
        /// `hourlyRate` and `valueShare` that is sent is rejected. With EXPERIENTIAL, no `planOptions.publishedPrice`
        /// and no comparables used, a CONSUMER app is valued at the typical monthly price of
        /// public apps of its `appType` (there is none for API_WRAPPER), shown as an estimate.
        /// That estimate is not used when it is too close to a typical user's usage cost, so
        /// the estimate alone never makes the verdict NOT_MONETIZABLE. The estimate exists only
        /// for CONSUMER: a PROSUMER or ENTERPRISE experiential app with no `planOptions.publishedPrice`
        /// and no usable comparables is priced from cost (verdict COST_ONLY, or COST_NOT_CHECKED
        /// when costs are not checked: no `unitCost`, or `costs.source` NONE; confidence LOW).
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [AWSConstantClassSource("Amazon.AppMonetization.ValueKind")]
        public Amazon.AppMonetization.ValueKind ValueKind { get; set; }
        #endregion
        
        #region Parameter ValueShare
        /// <summary>
        /// <para>
        /// The most a typical customer would pay for the
        /// app, as a share of the time value it saves them (`minutesSaved` / 60 times `hourlyRate`).
        /// Above 1 when the minutes understate the value. The value of one use of an action with
        /// `minutesSaved` is `minutesSaved` / 60 times `hourlyRate` times the share; the share
        /// does not apply to `moneySaved` or `valuePerUse`. When an action's value is above 0,
        /// each outside option's `monthlyCost` is also weighed at this share (see `OutsideOption`).
        /// Absent: the service's benchmark share. For PROSUMER this value scales the service's
        /// benchmark share instead of replacing it. With usable comparables the recommended price
        /// uses the service's benchmark share for comparables instead, but this value still sets
        /// the price from the app's value alone, which the confidence and the texts compare with.
        /// Rejected unless an action's `minutesSaved`, `moneySaved` or `valuePerUse` is above
        /// 0 and, besides, an action has `minutesSaved` (0 counts) or an outside option's `monthlyCost`
        /// is above 0: otherwise it changes nothing (with no value above 0 there is no value
        /// estimate, and an outside option counts in full). Rejected with `valueKind` EXPERIENTIAL.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public System.Double? ValueShare { get; set; }
        #endregion
        
        #region Parameter Features_Weight
        /// <summary>
        /// <para>
        /// How much each characteristic matters, shared by
        /// every customer type that has no `featureWeights` of its own; they also rank the comparables
        /// when more than 5 are usable. Weights are relative. Absent: equal weights.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </para>
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        [Alias("Features_Weights")]
        public System.Collections.Hashtable Features_Weight { get; set; }
        #endregion
        
        #region Parameter Select
        /// <summary>
        /// Use the -Select parameter to control the cmdlet output. The default value is '*'.
        /// Specifying -Select '*' will result in the cmdlet returning the whole service response (Amazon.AppMonetization.Model.GetPlanRecommendationResponse).
        /// Specifying the name of a property of type Amazon.AppMonetization.Model.GetPlanRecommendationResponse will result in that property being returned.
        /// Specifying -Select '^ParameterName' will result in the cmdlet returning the selected cmdlet parameter value.
        /// </summary>
        [System.Management.Automation.Parameter(ValueFromPipelineByPropertyName = true)]
        public string Select { get; set; } = "*";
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
                context.Select = CreateSelectDelegate<Amazon.AppMonetization.Model.GetPlanRecommendationResponse, GetAPPMPlanRecommendationCmdlet>(Select) ??
                    throw new System.ArgumentException("Invalid value for -Select parameter.", nameof(this.Select));
            }
            if (this.Action != null)
            {
                context.Action = new List<Amazon.AppMonetization.Model.BillableAction>(this.Action);
            }
            #if MODULAR
            if (this.Action == null && ParameterWasBound(nameof(this.Action)))
            {
                WriteWarning("You are passing $null as a value for parameter Action which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Alternatives_Comparable != null)
            {
                context.Alternatives_Comparable = new List<Amazon.AppMonetization.Model.Comparable>(this.Alternatives_Comparable);
            }
            context.Alternatives_ComparablesOptIn = this.Alternatives_ComparablesOptIn;
            if (this.Alternatives_OutsideOption != null)
            {
                context.Alternatives_OutsideOption = new List<Amazon.AppMonetization.Model.OutsideOption>(this.Alternatives_OutsideOption);
            }
            context.AppName = this.AppName;
            context.AppType = this.AppType;
            #if MODULAR
            if (this.AppType == null && ParameterWasBound(nameof(this.AppType)))
            {
                WriteWarning("You are passing $null as a value for parameter AppType which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            if (this.Context_CustomerTypeDescription != null)
            {
                context.Context_CustomerTypeDescription = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Context_CustomerTypeDescription.Keys)
                {
                    context.Context_CustomerTypeDescription.Add((String)hashKey, (System.String)(this.Context_CustomerTypeDescription[hashKey]));
                }
            }
            context.Context_ExpectedUsersBasis = this.Context_ExpectedUsersBasis;
            context.Context_NonAwsCostsNote = this.Context_NonAwsCostsNote;
            if (this.Context_UsageSource != null)
            {
                context.Context_UsageSource = new Dictionary<System.String, System.String>(StringComparer.Ordinal);
                foreach (var hashKey in this.Context_UsageSource.Keys)
                {
                    context.Context_UsageSource.Add((String)hashKey, (System.String)(this.Context_UsageSource[hashKey]));
                }
            }
            context.Context_ValueBasis = this.Context_ValueBasis;
            context.Costs_FixedMonthlyCost = this.Costs_FixedMonthlyCost;
            if (this.Costs_Margin != null)
            {
                context.Costs_Margin = new List<System.Double>(this.Costs_Margin);
            }
            context.Costs_Source = this.Costs_Source;
            if (this.Costs_Unknown != null)
            {
                context.Costs_Unknown = new List<System.String>(this.Costs_Unknown);
            }
            if (this.Features_AppScore != null)
            {
                context.Features_AppScore = new Dictionary<System.String, System.Double>(StringComparer.Ordinal);
                foreach (var hashKey in this.Features_AppScore.Keys)
                {
                    context.Features_AppScore.Add((String)hashKey, (System.Double)(this.Features_AppScore[hashKey]));
                }
            }
            if (this.Features_Weight != null)
            {
                context.Features_Weight = new Dictionary<System.String, System.Double>(StringComparer.Ordinal);
                foreach (var hashKey in this.Features_Weight.Keys)
                {
                    context.Features_Weight.Add((String)hashKey, (System.Double)(this.Features_Weight[hashKey]));
                }
            }
            context.HourlyRate = this.HourlyRate;
            context.Market_CheckoutDropOff_Flat = this.Market_CheckoutDropOff_Flat;
            context.Market_CheckoutDropOff_FreePlan = this.Market_CheckoutDropOff_FreePlan;
            context.Market_CheckoutDropOff_PerUse = this.Market_CheckoutDropOff_PerUse;
            context.Market_CheckoutDropOff_Tiered = this.Market_CheckoutDropOff_Tiered;
            if (this.Market_CustomerType != null)
            {
                context.Market_CustomerType = new List<Amazon.AppMonetization.Model.CustomerType>(this.Market_CustomerType);
            }
            context.Market_ExpectedUser = this.Market_ExpectedUser;
            context.Market_MeasuredConversion_PayingUser = this.Market_MeasuredConversion_PayingUser;
            context.Market_MeasuredConversion_User = this.Market_MeasuredConversion_User;
            context.PlanOptions_AnnualPlanInclusion = this.PlanOptions_AnnualPlanInclusion;
            context.PlanOptions_CreditPackInclusion = this.PlanOptions_CreditPackInclusion;
            context.PlanOptions_FreeTierInclusion = this.PlanOptions_FreeTierInclusion;
            context.PlanOptions_MaxTierInclusion = this.PlanOptions_MaxTierInclusion;
            if (this.PlanOptions_PlanPrice != null)
            {
                context.PlanOptions_PlanPrice = new List<Amazon.AppMonetization.Model.PlanPrice>(this.PlanOptions_PlanPrice);
            }
            context.PlanOptions_PricingModelPreference = this.PlanOptions_PricingModelPreference;
            context.PlanOptions_PublishedPrice_Amount = this.PlanOptions_PublishedPrice_Amount;
            context.PlanOptions_PublishedPrice_CurrencyCode = this.PlanOptions_PublishedPrice_CurrencyCode;
            context.Segment = this.Segment;
            #if MODULAR
            if (this.Segment == null && ParameterWasBound(nameof(this.Segment)))
            {
                WriteWarning("You are passing $null as a value for parameter Segment which is marked as required. In case you believe this parameter was incorrectly marked as required, report this by opening an issue at https://github.com/aws/aws-tools-for-powershell/issues.");
            }
            #endif
            context.ValueKind = this.ValueKind;
            context.ValueShare = this.ValueShare;
            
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
            var request = new Amazon.AppMonetization.Model.GetPlanRecommendationRequest();
            
            if (cmdletContext.Action != null)
            {
                request.Actions = cmdletContext.Action;
            }
            
             // populate Alternatives
            var requestAlternativesIsNull = true;
            request.Alternatives = new Amazon.AppMonetization.Model.AlternativeInputs();
            List<Amazon.AppMonetization.Model.Comparable> requestAlternatives_alternatives_Comparable = null;
            if (cmdletContext.Alternatives_Comparable != null)
            {
                requestAlternatives_alternatives_Comparable = cmdletContext.Alternatives_Comparable;
            }
            if (requestAlternatives_alternatives_Comparable != null)
            {
                request.Alternatives.Comparables = requestAlternatives_alternatives_Comparable;
                requestAlternativesIsNull = false;
            }
            Amazon.AppMonetization.ComparablesOptIn requestAlternatives_alternatives_ComparablesOptIn = null;
            if (cmdletContext.Alternatives_ComparablesOptIn != null)
            {
                requestAlternatives_alternatives_ComparablesOptIn = cmdletContext.Alternatives_ComparablesOptIn;
            }
            if (requestAlternatives_alternatives_ComparablesOptIn != null)
            {
                request.Alternatives.ComparablesOptIn = requestAlternatives_alternatives_ComparablesOptIn;
                requestAlternativesIsNull = false;
            }
            List<Amazon.AppMonetization.Model.OutsideOption> requestAlternatives_alternatives_OutsideOption = null;
            if (cmdletContext.Alternatives_OutsideOption != null)
            {
                requestAlternatives_alternatives_OutsideOption = cmdletContext.Alternatives_OutsideOption;
            }
            if (requestAlternatives_alternatives_OutsideOption != null)
            {
                request.Alternatives.OutsideOptions = requestAlternatives_alternatives_OutsideOption;
                requestAlternativesIsNull = false;
            }
             // determine if request.Alternatives should be set to null
            if (requestAlternativesIsNull)
            {
                request.Alternatives = null;
            }
            if (cmdletContext.AppName != null)
            {
                request.AppName = cmdletContext.AppName;
            }
            if (cmdletContext.AppType != null)
            {
                request.AppType = cmdletContext.AppType;
            }
            
             // populate Context
            var requestContextIsNull = true;
            request.Context = new Amazon.AppMonetization.Model.RequestContext();
            Dictionary<System.String, System.String> requestContext_context_CustomerTypeDescription = null;
            if (cmdletContext.Context_CustomerTypeDescription != null)
            {
                requestContext_context_CustomerTypeDescription = cmdletContext.Context_CustomerTypeDescription;
            }
            if (requestContext_context_CustomerTypeDescription != null)
            {
                request.Context.CustomerTypeDescriptions = requestContext_context_CustomerTypeDescription;
                requestContextIsNull = false;
            }
            System.String requestContext_context_ExpectedUsersBasis = null;
            if (cmdletContext.Context_ExpectedUsersBasis != null)
            {
                requestContext_context_ExpectedUsersBasis = cmdletContext.Context_ExpectedUsersBasis;
            }
            if (requestContext_context_ExpectedUsersBasis != null)
            {
                request.Context.ExpectedUsersBasis = requestContext_context_ExpectedUsersBasis;
                requestContextIsNull = false;
            }
            System.String requestContext_context_NonAwsCostsNote = null;
            if (cmdletContext.Context_NonAwsCostsNote != null)
            {
                requestContext_context_NonAwsCostsNote = cmdletContext.Context_NonAwsCostsNote;
            }
            if (requestContext_context_NonAwsCostsNote != null)
            {
                request.Context.NonAwsCostsNote = requestContext_context_NonAwsCostsNote;
                requestContextIsNull = false;
            }
            Dictionary<System.String, System.String> requestContext_context_UsageSource = null;
            if (cmdletContext.Context_UsageSource != null)
            {
                requestContext_context_UsageSource = cmdletContext.Context_UsageSource;
            }
            if (requestContext_context_UsageSource != null)
            {
                request.Context.UsageSources = requestContext_context_UsageSource;
                requestContextIsNull = false;
            }
            System.String requestContext_context_ValueBasis = null;
            if (cmdletContext.Context_ValueBasis != null)
            {
                requestContext_context_ValueBasis = cmdletContext.Context_ValueBasis;
            }
            if (requestContext_context_ValueBasis != null)
            {
                request.Context.ValueBasis = requestContext_context_ValueBasis;
                requestContextIsNull = false;
            }
             // determine if request.Context should be set to null
            if (requestContextIsNull)
            {
                request.Context = null;
            }
            
             // populate Costs
            var requestCostsIsNull = true;
            request.Costs = new Amazon.AppMonetization.Model.CostInputs();
            System.Double? requestCosts_costs_FixedMonthlyCost = null;
            if (cmdletContext.Costs_FixedMonthlyCost != null)
            {
                requestCosts_costs_FixedMonthlyCost = cmdletContext.Costs_FixedMonthlyCost.Value;
            }
            if (requestCosts_costs_FixedMonthlyCost != null)
            {
                request.Costs.FixedMonthlyCost = requestCosts_costs_FixedMonthlyCost.Value;
                requestCostsIsNull = false;
            }
            List<System.Double> requestCosts_costs_Margin = null;
            if (cmdletContext.Costs_Margin != null)
            {
                requestCosts_costs_Margin = cmdletContext.Costs_Margin;
            }
            if (requestCosts_costs_Margin != null)
            {
                request.Costs.Margins = requestCosts_costs_Margin;
                requestCostsIsNull = false;
            }
            Amazon.AppMonetization.CostSource requestCosts_costs_Source = null;
            if (cmdletContext.Costs_Source != null)
            {
                requestCosts_costs_Source = cmdletContext.Costs_Source;
            }
            if (requestCosts_costs_Source != null)
            {
                request.Costs.Source = requestCosts_costs_Source;
                requestCostsIsNull = false;
            }
            List<System.String> requestCosts_costs_Unknown = null;
            if (cmdletContext.Costs_Unknown != null)
            {
                requestCosts_costs_Unknown = cmdletContext.Costs_Unknown;
            }
            if (requestCosts_costs_Unknown != null)
            {
                request.Costs.Unknown = requestCosts_costs_Unknown;
                requestCostsIsNull = false;
            }
             // determine if request.Costs should be set to null
            if (requestCostsIsNull)
            {
                request.Costs = null;
            }
            
             // populate Features
            var requestFeaturesIsNull = true;
            request.Features = new Amazon.AppMonetization.Model.FeatureScores();
            Dictionary<System.String, System.Double> requestFeatures_features_AppScore = null;
            if (cmdletContext.Features_AppScore != null)
            {
                requestFeatures_features_AppScore = cmdletContext.Features_AppScore;
            }
            if (requestFeatures_features_AppScore != null)
            {
                request.Features.AppScores = requestFeatures_features_AppScore;
                requestFeaturesIsNull = false;
            }
            Dictionary<System.String, System.Double> requestFeatures_features_Weight = null;
            if (cmdletContext.Features_Weight != null)
            {
                requestFeatures_features_Weight = cmdletContext.Features_Weight;
            }
            if (requestFeatures_features_Weight != null)
            {
                request.Features.Weights = requestFeatures_features_Weight;
                requestFeaturesIsNull = false;
            }
             // determine if request.Features should be set to null
            if (requestFeaturesIsNull)
            {
                request.Features = null;
            }
            if (cmdletContext.HourlyRate != null)
            {
                request.HourlyRate = cmdletContext.HourlyRate.Value;
            }
            
             // populate Market
            var requestMarketIsNull = true;
            request.Market = new Amazon.AppMonetization.Model.MarketInputs();
            List<Amazon.AppMonetization.Model.CustomerType> requestMarket_market_CustomerType = null;
            if (cmdletContext.Market_CustomerType != null)
            {
                requestMarket_market_CustomerType = cmdletContext.Market_CustomerType;
            }
            if (requestMarket_market_CustomerType != null)
            {
                request.Market.CustomerTypes = requestMarket_market_CustomerType;
                requestMarketIsNull = false;
            }
            System.Int64? requestMarket_market_ExpectedUser = null;
            if (cmdletContext.Market_ExpectedUser != null)
            {
                requestMarket_market_ExpectedUser = cmdletContext.Market_ExpectedUser.Value;
            }
            if (requestMarket_market_ExpectedUser != null)
            {
                request.Market.ExpectedUsers = requestMarket_market_ExpectedUser.Value;
                requestMarketIsNull = false;
            }
            Amazon.AppMonetization.Model.MeasuredConversion requestMarket_market_MeasuredConversion = null;
            
             // populate MeasuredConversion
            var requestMarket_market_MeasuredConversionIsNull = true;
            requestMarket_market_MeasuredConversion = new Amazon.AppMonetization.Model.MeasuredConversion();
            System.Int64? requestMarket_market_MeasuredConversion_market_MeasuredConversion_PayingUser = null;
            if (cmdletContext.Market_MeasuredConversion_PayingUser != null)
            {
                requestMarket_market_MeasuredConversion_market_MeasuredConversion_PayingUser = cmdletContext.Market_MeasuredConversion_PayingUser.Value;
            }
            if (requestMarket_market_MeasuredConversion_market_MeasuredConversion_PayingUser != null)
            {
                requestMarket_market_MeasuredConversion.PayingUsers = requestMarket_market_MeasuredConversion_market_MeasuredConversion_PayingUser.Value;
                requestMarket_market_MeasuredConversionIsNull = false;
            }
            System.Int64? requestMarket_market_MeasuredConversion_market_MeasuredConversion_User = null;
            if (cmdletContext.Market_MeasuredConversion_User != null)
            {
                requestMarket_market_MeasuredConversion_market_MeasuredConversion_User = cmdletContext.Market_MeasuredConversion_User.Value;
            }
            if (requestMarket_market_MeasuredConversion_market_MeasuredConversion_User != null)
            {
                requestMarket_market_MeasuredConversion.Users = requestMarket_market_MeasuredConversion_market_MeasuredConversion_User.Value;
                requestMarket_market_MeasuredConversionIsNull = false;
            }
             // determine if requestMarket_market_MeasuredConversion should be set to null
            if (requestMarket_market_MeasuredConversionIsNull)
            {
                requestMarket_market_MeasuredConversion = null;
            }
            if (requestMarket_market_MeasuredConversion != null)
            {
                request.Market.MeasuredConversion = requestMarket_market_MeasuredConversion;
                requestMarketIsNull = false;
            }
            Amazon.AppMonetization.Model.CheckoutDropOff requestMarket_market_CheckoutDropOff = null;
            
             // populate CheckoutDropOff
            var requestMarket_market_CheckoutDropOffIsNull = true;
            requestMarket_market_CheckoutDropOff = new Amazon.AppMonetization.Model.CheckoutDropOff();
            System.Double? requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_Flat = null;
            if (cmdletContext.Market_CheckoutDropOff_Flat != null)
            {
                requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_Flat = cmdletContext.Market_CheckoutDropOff_Flat.Value;
            }
            if (requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_Flat != null)
            {
                requestMarket_market_CheckoutDropOff.Flat = requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_Flat.Value;
                requestMarket_market_CheckoutDropOffIsNull = false;
            }
            System.Double? requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_FreePlan = null;
            if (cmdletContext.Market_CheckoutDropOff_FreePlan != null)
            {
                requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_FreePlan = cmdletContext.Market_CheckoutDropOff_FreePlan.Value;
            }
            if (requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_FreePlan != null)
            {
                requestMarket_market_CheckoutDropOff.FreePlan = requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_FreePlan.Value;
                requestMarket_market_CheckoutDropOffIsNull = false;
            }
            System.Double? requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_PerUse = null;
            if (cmdletContext.Market_CheckoutDropOff_PerUse != null)
            {
                requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_PerUse = cmdletContext.Market_CheckoutDropOff_PerUse.Value;
            }
            if (requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_PerUse != null)
            {
                requestMarket_market_CheckoutDropOff.PerUse = requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_PerUse.Value;
                requestMarket_market_CheckoutDropOffIsNull = false;
            }
            System.Double? requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_Tiered = null;
            if (cmdletContext.Market_CheckoutDropOff_Tiered != null)
            {
                requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_Tiered = cmdletContext.Market_CheckoutDropOff_Tiered.Value;
            }
            if (requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_Tiered != null)
            {
                requestMarket_market_CheckoutDropOff.Tiered = requestMarket_market_CheckoutDropOff_market_CheckoutDropOff_Tiered.Value;
                requestMarket_market_CheckoutDropOffIsNull = false;
            }
             // determine if requestMarket_market_CheckoutDropOff should be set to null
            if (requestMarket_market_CheckoutDropOffIsNull)
            {
                requestMarket_market_CheckoutDropOff = null;
            }
            if (requestMarket_market_CheckoutDropOff != null)
            {
                request.Market.CheckoutDropOff = requestMarket_market_CheckoutDropOff;
                requestMarketIsNull = false;
            }
             // determine if request.Market should be set to null
            if (requestMarketIsNull)
            {
                request.Market = null;
            }
            
             // populate PlanOptions
            var requestPlanOptionsIsNull = true;
            request.PlanOptions = new Amazon.AppMonetization.Model.PlanOptions();
            Amazon.AppMonetization.PlanInclusion requestPlanOptions_planOptions_AnnualPlanInclusion = null;
            if (cmdletContext.PlanOptions_AnnualPlanInclusion != null)
            {
                requestPlanOptions_planOptions_AnnualPlanInclusion = cmdletContext.PlanOptions_AnnualPlanInclusion;
            }
            if (requestPlanOptions_planOptions_AnnualPlanInclusion != null)
            {
                request.PlanOptions.AnnualPlanInclusion = requestPlanOptions_planOptions_AnnualPlanInclusion;
                requestPlanOptionsIsNull = false;
            }
            Amazon.AppMonetization.PlanInclusion requestPlanOptions_planOptions_CreditPackInclusion = null;
            if (cmdletContext.PlanOptions_CreditPackInclusion != null)
            {
                requestPlanOptions_planOptions_CreditPackInclusion = cmdletContext.PlanOptions_CreditPackInclusion;
            }
            if (requestPlanOptions_planOptions_CreditPackInclusion != null)
            {
                request.PlanOptions.CreditPackInclusion = requestPlanOptions_planOptions_CreditPackInclusion;
                requestPlanOptionsIsNull = false;
            }
            Amazon.AppMonetization.PlanInclusion requestPlanOptions_planOptions_FreeTierInclusion = null;
            if (cmdletContext.PlanOptions_FreeTierInclusion != null)
            {
                requestPlanOptions_planOptions_FreeTierInclusion = cmdletContext.PlanOptions_FreeTierInclusion;
            }
            if (requestPlanOptions_planOptions_FreeTierInclusion != null)
            {
                request.PlanOptions.FreeTierInclusion = requestPlanOptions_planOptions_FreeTierInclusion;
                requestPlanOptionsIsNull = false;
            }
            Amazon.AppMonetization.PlanInclusion requestPlanOptions_planOptions_MaxTierInclusion = null;
            if (cmdletContext.PlanOptions_MaxTierInclusion != null)
            {
                requestPlanOptions_planOptions_MaxTierInclusion = cmdletContext.PlanOptions_MaxTierInclusion;
            }
            if (requestPlanOptions_planOptions_MaxTierInclusion != null)
            {
                request.PlanOptions.MaxTierInclusion = requestPlanOptions_planOptions_MaxTierInclusion;
                requestPlanOptionsIsNull = false;
            }
            List<Amazon.AppMonetization.Model.PlanPrice> requestPlanOptions_planOptions_PlanPrice = null;
            if (cmdletContext.PlanOptions_PlanPrice != null)
            {
                requestPlanOptions_planOptions_PlanPrice = cmdletContext.PlanOptions_PlanPrice;
            }
            if (requestPlanOptions_planOptions_PlanPrice != null)
            {
                request.PlanOptions.PlanPrices = requestPlanOptions_planOptions_PlanPrice;
                requestPlanOptionsIsNull = false;
            }
            Amazon.AppMonetization.PricingModel requestPlanOptions_planOptions_PricingModelPreference = null;
            if (cmdletContext.PlanOptions_PricingModelPreference != null)
            {
                requestPlanOptions_planOptions_PricingModelPreference = cmdletContext.PlanOptions_PricingModelPreference;
            }
            if (requestPlanOptions_planOptions_PricingModelPreference != null)
            {
                request.PlanOptions.PricingModelPreference = requestPlanOptions_planOptions_PricingModelPreference;
                requestPlanOptionsIsNull = false;
            }
            Amazon.AppMonetization.Model.PublishedPrice requestPlanOptions_planOptions_PublishedPrice = null;
            
             // populate PublishedPrice
            var requestPlanOptions_planOptions_PublishedPriceIsNull = true;
            requestPlanOptions_planOptions_PublishedPrice = new Amazon.AppMonetization.Model.PublishedPrice();
            System.String requestPlanOptions_planOptions_PublishedPrice_planOptions_PublishedPrice_Amount = null;
            if (cmdletContext.PlanOptions_PublishedPrice_Amount != null)
            {
                requestPlanOptions_planOptions_PublishedPrice_planOptions_PublishedPrice_Amount = cmdletContext.PlanOptions_PublishedPrice_Amount;
            }
            if (requestPlanOptions_planOptions_PublishedPrice_planOptions_PublishedPrice_Amount != null)
            {
                requestPlanOptions_planOptions_PublishedPrice.Amount = requestPlanOptions_planOptions_PublishedPrice_planOptions_PublishedPrice_Amount;
                requestPlanOptions_planOptions_PublishedPriceIsNull = false;
            }
            System.String requestPlanOptions_planOptions_PublishedPrice_planOptions_PublishedPrice_CurrencyCode = null;
            if (cmdletContext.PlanOptions_PublishedPrice_CurrencyCode != null)
            {
                requestPlanOptions_planOptions_PublishedPrice_planOptions_PublishedPrice_CurrencyCode = cmdletContext.PlanOptions_PublishedPrice_CurrencyCode;
            }
            if (requestPlanOptions_planOptions_PublishedPrice_planOptions_PublishedPrice_CurrencyCode != null)
            {
                requestPlanOptions_planOptions_PublishedPrice.CurrencyCode = requestPlanOptions_planOptions_PublishedPrice_planOptions_PublishedPrice_CurrencyCode;
                requestPlanOptions_planOptions_PublishedPriceIsNull = false;
            }
             // determine if requestPlanOptions_planOptions_PublishedPrice should be set to null
            if (requestPlanOptions_planOptions_PublishedPriceIsNull)
            {
                requestPlanOptions_planOptions_PublishedPrice = null;
            }
            if (requestPlanOptions_planOptions_PublishedPrice != null)
            {
                request.PlanOptions.PublishedPrice = requestPlanOptions_planOptions_PublishedPrice;
                requestPlanOptionsIsNull = false;
            }
             // determine if request.PlanOptions should be set to null
            if (requestPlanOptionsIsNull)
            {
                request.PlanOptions = null;
            }
            if (cmdletContext.Segment != null)
            {
                request.Segment = cmdletContext.Segment;
            }
            if (cmdletContext.ValueKind != null)
            {
                request.ValueKind = cmdletContext.ValueKind;
            }
            if (cmdletContext.ValueShare != null)
            {
                request.ValueShare = cmdletContext.ValueShare.Value;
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
        
        private Amazon.AppMonetization.Model.GetPlanRecommendationResponse CallAWSServiceOperation(IAmazonAppMonetization client, Amazon.AppMonetization.Model.GetPlanRecommendationRequest request)
        {
            Utils.Common.WriteVerboseEndpointMessage(this, client.Config, "AWS App Monetization", "GetPlanRecommendation");
            try
            {
                return client.GetPlanRecommendationAsync(request, _cancellationTokenSource.Token).GetAwaiter().GetResult();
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
            public List<Amazon.AppMonetization.Model.BillableAction> Action { get; set; }
            public List<Amazon.AppMonetization.Model.Comparable> Alternatives_Comparable { get; set; }
            public Amazon.AppMonetization.ComparablesOptIn Alternatives_ComparablesOptIn { get; set; }
            public List<Amazon.AppMonetization.Model.OutsideOption> Alternatives_OutsideOption { get; set; }
            public System.String AppName { get; set; }
            public Amazon.AppMonetization.PlanRecommendationAppType AppType { get; set; }
            public Dictionary<System.String, System.String> Context_CustomerTypeDescription { get; set; }
            public System.String Context_ExpectedUsersBasis { get; set; }
            public System.String Context_NonAwsCostsNote { get; set; }
            public Dictionary<System.String, System.String> Context_UsageSource { get; set; }
            public System.String Context_ValueBasis { get; set; }
            public System.Double? Costs_FixedMonthlyCost { get; set; }
            public List<System.Double> Costs_Margin { get; set; }
            public Amazon.AppMonetization.CostSource Costs_Source { get; set; }
            public List<System.String> Costs_Unknown { get; set; }
            public Dictionary<System.String, System.Double> Features_AppScore { get; set; }
            public Dictionary<System.String, System.Double> Features_Weight { get; set; }
            public System.Double? HourlyRate { get; set; }
            public System.Double? Market_CheckoutDropOff_Flat { get; set; }
            public System.Double? Market_CheckoutDropOff_FreePlan { get; set; }
            public System.Double? Market_CheckoutDropOff_PerUse { get; set; }
            public System.Double? Market_CheckoutDropOff_Tiered { get; set; }
            public List<Amazon.AppMonetization.Model.CustomerType> Market_CustomerType { get; set; }
            public System.Int64? Market_ExpectedUser { get; set; }
            public System.Int64? Market_MeasuredConversion_PayingUser { get; set; }
            public System.Int64? Market_MeasuredConversion_User { get; set; }
            public Amazon.AppMonetization.PlanInclusion PlanOptions_AnnualPlanInclusion { get; set; }
            public Amazon.AppMonetization.PlanInclusion PlanOptions_CreditPackInclusion { get; set; }
            public Amazon.AppMonetization.PlanInclusion PlanOptions_FreeTierInclusion { get; set; }
            public Amazon.AppMonetization.PlanInclusion PlanOptions_MaxTierInclusion { get; set; }
            public List<Amazon.AppMonetization.Model.PlanPrice> PlanOptions_PlanPrice { get; set; }
            public Amazon.AppMonetization.PricingModel PlanOptions_PricingModelPreference { get; set; }
            public System.String PlanOptions_PublishedPrice_Amount { get; set; }
            public System.String PlanOptions_PublishedPrice_CurrencyCode { get; set; }
            public Amazon.AppMonetization.CustomerSegment Segment { get; set; }
            public Amazon.AppMonetization.ValueKind ValueKind { get; set; }
            public System.Double? ValueShare { get; set; }
            public System.Func<Amazon.AppMonetization.Model.GetPlanRecommendationResponse, GetAPPMPlanRecommendationCmdlet, object> Select { get; set; } =
                (response, cmdlet) => response;
        }
        
    }
}
