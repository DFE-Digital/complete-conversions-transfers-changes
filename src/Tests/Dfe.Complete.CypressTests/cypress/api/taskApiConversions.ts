import { ProjectType, RPAOption, TaskApi, TaskDataId } from "cypress/api/taskApi";

interface UpdateCheckAccuracyOfHigherNeedsTaskRequest {
    taskDataId: TaskDataId;
    confirmNumber?: boolean;
    confirmPublishedNumber?: boolean;
    confirmPublishedIncorrectNumber?: boolean;
    checkReturnedForm?: boolean;
    sendForm?: boolean;
    notApplicable?: boolean;
}

interface UpdateCompleteNotificationOfChangeTaskRequest {
    taskDataId: TaskDataId;
    notApplicable?: boolean;
    tellLocalAuthority?: boolean;
    checkDocument?: boolean;
    sendDocument?: boolean;
}

interface UpdateConfirmStatutoryConsultationTaskRequest {
    taskDataId: TaskDataId;
    notApplicable?: boolean;
    statutoryConsultationComplete?: boolean;
}

interface UpdateConfirmAcademyOpenedDateTaskRequest {
    taskDataId: TaskDataId;
    academyOpenedDate?: string | null;
}

interface UpdateConfirmAcademyRiskProtectionArrangementsTaskRequest {
    taskDataId: TaskDataId;
    projectType: ProjectType;
    rpaPolicyConfirm?: boolean;
    rpaOption?: RPAOption;
    rpaReason?: string;
}

interface UpdateConfirmAllConditionsMetTaskRequest {
    projectId: TaskDataId;
    confirm?: boolean;
}

interface UpdateShareInformationAboutOpeningTaskRequest {
    taskDataId: TaskDataId;
    shareInformationEmail?: boolean;
}


interface UpdateConfirmSchoolHasCompletedAllActionsTaskRequest {
    taskDataId: TaskDataId;
    emailed?: boolean;
    saved?: boolean;
}

interface UpdateConfirmSchoolBankDetailsTaskRequest {
    taskDataId: TaskDataId;
    sent?: boolean;
    submitted?: boolean;
}

interface UpdateDirectionToTransferTaskRequest {
    taskDataId: TaskDataId;
    notApplicable?: boolean;
    received?: boolean;
    cleared?: boolean;
    signed?: boolean;
    saved?: boolean;
}

interface UpdateLandQuestionnaireTaskRequest {
    taskDataId: TaskDataId;
    landQuestionnaireReceived?: boolean;
    landQuestionnaireCleared?: boolean;
    landQuestionnaireSigned?: boolean;
    landQuestionnaireSaved?: boolean;
    landRegistryTitlePlansReceived?: boolean;
    landRegistryTitlePlansCleared?: boolean;
    landRegistryTitlePlansSaved?: boolean;
}

interface UpdateOneHundredAndTwentyFiveYearLeaseTaskRequest {
    taskDataId: TaskDataId;
    notApplicable?: boolean;
    confirm?: boolean;
    email?: boolean;
    receive?: boolean;
    save?: boolean;
}

interface UpdateProcessConversionSupportGrantTaskRequest {
    taskDataId: TaskDataId;
    notApplicable?: boolean;
    conversionGrantCheckVendorAccount?: boolean;
    conversionGrantPaymentForm?: boolean;
    conversionGrantSendInformation?: boolean;
    conversionGrantSharePaymentDate?: boolean;
}

interface UpdateSubleasesTaskRequest {
    taskDataId: TaskDataId;
    notApplicable?: boolean;
    received?: boolean;
    cleared?: boolean;
    signed?: boolean;
    saved?: boolean;
    emailSigned?: boolean;
    saveSigned?: boolean;
    receiveSigned?: boolean;
}

interface UpdateThirdPartyLeasesTaskRequest {
    taskDataId: { value: string };
    notApplicable: boolean;
    email: boolean;
    receive: boolean;
    save: boolean;
}

interface UpdateTenancyAtWillTaskRequest {
    taskDataId: TaskDataId;
    notApplicable?: boolean;
    emailSigned?: boolean;
    saveSigned?: boolean;
    receiveSigned?: boolean;
    beingUsed?: boolean;
    received?: boolean;
    cleared?: boolean;
}

interface UpdatePostDecisionActionsTaskRequest {
    taskDataId: TaskDataId;
    applicationUploaded?: boolean;
    academyOrderUploaded?: boolean;
    laProformaUploaded?: boolean;
}

interface UpdateTupeConsultationTaskRequest {
    taskDataId: TaskDataId;
    projectType: ProjectType;
    completed?: boolean;
}

interface UpdateTrustModificationOrderTaskRequest {
    taskDataId: TaskDataId;
    notApplicable?: boolean;
    received?: boolean;
    sent?: boolean;
    cleared?: boolean;
    saved?: boolean;
}

interface UpdatePrivateFinanceInitiativeTaskRequest {
    taskDataId: TaskDataId;
    projectType: ProjectType;
    notApplicable?: boolean | null;
    supplementaryFundingAgreementPfiClausesInserted?: boolean | null;
    masterFundingAgreementPfiClausesInserted?: boolean | null;
    received?: boolean | null;
    documentsSentToSOPUForClearance?: boolean | null;
    cleared?: boolean | null;
    draftSaved?: boolean | null;
    signedByAllStakeHolders?: boolean | null;
    finalVersionSavedInSharepointFolder?: boolean | null;
}

class TaskApiConversions extends TaskApi {
    public updateCheckAccuracyOfHigherNeedsTask(requestBody: UpdateCheckAccuracyOfHigherNeedsTaskRequest) {
        return this.taskDataBaseRequest<void>("CheckAccuracyOfHigherNeeds", requestBody);
    }

    public updateCompleteNotificationOfChangeTask(requestBody: UpdateCompleteNotificationOfChangeTaskRequest) {
        return this.taskDataBaseRequest<void>("CompleteNotificationOfChange", requestBody);
    }

    public updateConfirmStatutoryConsultationTask(requestBody: UpdateConfirmStatutoryConsultationTaskRequest) {
        return this.taskDataBaseRequest<void>("ConfirmStatutoryConsultation", requestBody);
    }

    public updateConfirmAcademyOpenedDateTask(requestBody: UpdateConfirmAcademyOpenedDateTaskRequest) {
        return this.taskDataBaseRequest<void>("ConfirmAcademyOpenedDate", requestBody);
    }

    public updateConfirmAcademyRiskProtectionArrangementsTask(
        requestBody: UpdateConfirmAcademyRiskProtectionArrangementsTaskRequest,
    ) {
        return this.taskDataBaseRequest<void>("ConfirmAcademyRiskProtectionArrangements", requestBody);
    }

    public updateConfirmAllConditionsMetTask(requestBody: UpdateConfirmAllConditionsMetTaskRequest) {
        return this.taskDataBaseRequest<void>("ConfirmAllConditionsMet", requestBody);
    }

    public updateShareInformationAboutOpeningTask(requestBody: UpdateShareInformationAboutOpeningTaskRequest) {
        return this.taskDataBaseRequest<void>("UpdateShareInformationAboutOpening", requestBody);
    }

    public updateConfirmSchoolHasCompletedAllActionsTask(
        requestBody: UpdateConfirmSchoolHasCompletedAllActionsTaskRequest,
    ) {
        return this.taskDataBaseRequest<void>("UpdateConfirmSchoolHasCompletedAllActions", requestBody);
    }

    public updateConfirmSchoolBankDetailsTask(requestBody: UpdateConfirmSchoolBankDetailsTaskRequest) {
        return this.taskDataBaseRequest<void>("ConfirmSchoolBankDetails", requestBody);
    }

    public updateDirectionToTransferTask(requestBody: UpdateDirectionToTransferTaskRequest) {
        return this.taskDataBaseRequest<void>("DirectionToTransfer", requestBody);
    }

    public updateLandQuestionnaireTask(requestBody: UpdateLandQuestionnaireTaskRequest) {
        return this.taskDataBaseRequest<void>("LandQuestionnaire", requestBody);
    }

    public updateOneHundredAndTwentyFiveYearLeaseTask(requestBody: UpdateOneHundredAndTwentyFiveYearLeaseTaskRequest) {
        return this.taskDataBaseRequest<void>("OneHundredAndTwentyFiveYearLease", requestBody);
    }

    public updateProcessConversionSupportGrantTask(requestBody: UpdateProcessConversionSupportGrantTaskRequest) {
        return this.taskDataBaseRequest<void>("ProcessConversionSupportGrant", requestBody);
    }

    public updateSubleasesTask(requestBody: UpdateSubleasesTaskRequest) {
        return this.taskDataBaseRequest<void>("Subleases", requestBody);
    }

    public updateThirdPartyLeasesTask(requestBody: UpdateThirdPartyLeasesTaskRequest) {
        return this.taskDataBaseRequest<void>("ThirdPartyLeases", requestBody);
    }

    public updateTenancyAtWillTask(requestBody: UpdateTenancyAtWillTaskRequest) {
        return this.taskDataBaseRequest<void>("TenancyAtWill", requestBody);
    }

    public updatePostDecisionActionsTask(requestBody: UpdatePostDecisionActionsTaskRequest) {
        return this.taskDataBaseRequest<void>("PostDecisionActions", requestBody);
    }

    public updateTrustModificationOrderTask(requestBody: UpdateTrustModificationOrderTaskRequest) {
        return this.taskDataBaseRequest<void>("TrustModificationOrder", requestBody);
    }

    public updateTupeConsultationTask(requestBody: UpdateTupeConsultationTaskRequest) {
        return this.taskDataBaseRequest<void>("TupeConsultation", requestBody);
    }

    public updatePrivateFinanceInitiativeTask(requestBody: UpdatePrivateFinanceInitiativeTaskRequest) {
        return this.taskDataBaseRequest<void>("PrivateFinanceInitiative", requestBody);
    }
}

const taskApiConversions = new TaskApiConversions();

export default taskApiConversions;
