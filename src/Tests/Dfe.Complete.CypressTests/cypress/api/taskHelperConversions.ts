import { TaskHelper, TaskStatus } from "cypress/api/taskHelper";
import taskApiConversions from "cypress/api/taskApiConversions";
import { ProjectType, RPAOption } from "cypress/api/taskApi";

class TaskHelperConversions extends TaskHelper {
    public updateCheckAccuracyOfHigherNeeds(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            confirmNumber: false,
            confirmPublishedNumber: false,
            confirmPublishedIncorrectNumber: false,
            checkReturnedForm: false,
            sendForm: false,
            notApplicable: false,
        };

        switch (status) {
            case "notApplicable":
                return taskApiConversions.updateCheckAccuracyOfHigherNeedsTask({
                    ...defaultBody,
                    notApplicable: true,
                });

            case "inProgress":
                return taskApiConversions.updateCheckAccuracyOfHigherNeedsTask({
                    ...defaultBody,
                    confirmNumber: true,
                });

            case "completed":
                return taskApiConversions.updateCheckAccuracyOfHigherNeedsTask({
                    ...defaultBody,
                    confirmPublishedNumber: true,
                });

            default:
                return taskApiConversions.updateCheckAccuracyOfHigherNeedsTask(defaultBody);
        }
    }

    public updateCompleteNotificationOfChange(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            notApplicable: false,
            tellLocalAuthority: false,
            checkDocument: false,
            sendDocument: false,
        };

        switch (status) {
            case "notApplicable":
                return taskApiConversions.updateCompleteNotificationOfChangeTask({
                    ...defaultBody,
                    notApplicable: true,
                });

            case "inProgress":
                return taskApiConversions.updateCompleteNotificationOfChangeTask({
                    ...defaultBody,
                    tellLocalAuthority: true,
                });

            case "completed":
                return taskApiConversions.updateCompleteNotificationOfChangeTask({
                    taskDataId: { value: taskDataId },
                    notApplicable: false,
                    tellLocalAuthority: true,
                    checkDocument: true,
                    sendDocument: true,
                });

            default:
                return taskApiConversions.updateCompleteNotificationOfChangeTask(defaultBody);
        }
    }

    public updateConfirmAcademyOpenedDate(taskDataId: string, academyOpenedDate?: string) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            academyOpenedDate: academyOpenedDate || null,
        };

        return taskApiConversions.updateConfirmAcademyOpenedDateTask(defaultBody);
    }

    public updateConfirmAllConditionsMet(projectId: string, status: TaskStatus) {
        if (status === "completed") {
            return taskApiConversions.updateConfirmAllConditionsMetTask({
                projectId: { value: projectId },
                confirm: true,
            });
        }

        return taskApiConversions.updateConfirmAllConditionsMetTask({
            projectId: { value: projectId },
            confirm: false,
        });
    }

    public updateShareInformationAboutOpening(taskDataId: string, shareInformationEmail?: boolean) {
        return taskApiConversions.updateShareInformationAboutOpeningTask({
            taskDataId: { value: taskDataId },
            shareInformationEmail: shareInformationEmail ?? true,
        });
    }

    updateConfirmSchoolHasCompletedAllActions(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            emailed: false,
            saved: false,
        };

        switch (status) {
            case "inProgress":
                return taskApiConversions.updateConfirmSchoolHasCompletedAllActionsTask({
                    ...defaultBody,
                    emailed: true,
                });

            case "completed":
                return taskApiConversions.updateConfirmSchoolHasCompletedAllActionsTask({
                    taskDataId: { value: taskDataId },
                    emailed: true,
                    saved: true,
                });

            default:
                return taskApiConversions.updateConfirmSchoolHasCompletedAllActionsTask(defaultBody);
        }
    }

    updateConfirmSchoolBankDetails(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            sent: false,
            submitted: false,
        };

        switch (status) {

            case "inProgress":
                return taskApiConversions.updateConfirmSchoolBankDetailsTask({
                    ...defaultBody,
                    sent: true,
                });

            case "completed":
                return taskApiConversions.updateConfirmSchoolBankDetailsTask({
                    taskDataId: { value: taskDataId },
                    sent: true,
                    submitted: true,
                });

            default:
                return taskApiConversions.updateConfirmSchoolBankDetailsTask(defaultBody);
        }
    }

    updateDirectionToTransfer(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            notApplicable: false,
            received: false,
            cleared: false,
            signed: false,
            saved: false,
        };
        switch (status) {
            case "notApplicable":
                return taskApiConversions.updateDirectionToTransferTask({
                    ...defaultBody,
                    notApplicable: true,
                });
            case "inProgress":
                return taskApiConversions.updateDirectionToTransferTask({
                    ...defaultBody,
                    received: true,
                });

            case "completed":
                return taskApiConversions.updateDirectionToTransferTask({
                    taskDataId: { value: taskDataId },
                    notApplicable: false,
                    received: true,
                    cleared: true,
                    signed: true,
                    saved: true,
                });

            default:
                return taskApiConversions.updateDirectionToTransferTask(defaultBody);
        }
    }

    updateLandQuestionnaire(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            landQuestionnaireReceived: false,
            landQuestionnaireCleared: false,
            landQuestionnaireSigned: false,
            landQuestionnaireSaved: false,
            landRegistryTitlePlansReceived: false,
            landRegistryTitlePlansCleared: false,
            landRegistryTitlePlansSaved: false,
        };
        switch (status) {
            case "inProgress":
                return taskApiConversions.updateLandQuestionnaireTask({
                    ...defaultBody,
                    landQuestionnaireReceived: true,
                });

            case "completed":
                return taskApiConversions.updateLandQuestionnaireTask({
                    taskDataId: { value: taskDataId },
                    landQuestionnaireReceived: true,
                    landQuestionnaireCleared: true,
                    landQuestionnaireSigned: true,
                    landQuestionnaireSaved: true,
                    landRegistryTitlePlansReceived: true,
                    landRegistryTitlePlansCleared: true,
                    landRegistryTitlePlansSaved: true,
                });

            default:
                return taskApiConversions.updateLandQuestionnaireTask(defaultBody);
        }
    }

    updateOneHundredAndTwentyFiveYearLease(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            notApplicable: false,
            confirm: false,
            email: false,
            receive: false,
            save: false,
        };
        switch (status) {
            case "notApplicable":
                return taskApiConversions.updateOneHundredAndTwentyFiveYearLeaseTask({
                    ...defaultBody,
                    notApplicable: true,
                });

            case "inProgress":
                return taskApiConversions.updateOneHundredAndTwentyFiveYearLeaseTask({
                    ...defaultBody,
                    email: true,
                });

            case "completed":
                return taskApiConversions.updateOneHundredAndTwentyFiveYearLeaseTask({
                    taskDataId: { value: taskDataId },
                    notApplicable: false,
                    confirm: true,
                    email: true,
                    receive: true,
                    save: true,
                });

            default:
                return taskApiConversions.updateOneHundredAndTwentyFiveYearLeaseTask(defaultBody);
        }
    }

    updateProcessConversionSupportGrant(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            notApplicable: false,
            conversionGrantCheckVendorAccount: false,
            conversionGrantPaymentForm: false,
            conversionGrantSendInformation: false,
            conversionGrantSharePaymentDate: false,
        };

        switch (status) {
            case "notApplicable":
                return taskApiConversions.updateProcessConversionSupportGrantTask({
                    ...defaultBody,
                    notApplicable: true,
                });

            case "inProgress":
                return taskApiConversions.updateProcessConversionSupportGrantTask({
                    ...defaultBody,
                    conversionGrantCheckVendorAccount: true,
                });

            case "completed":
                return taskApiConversions.updateProcessConversionSupportGrantTask({
                    ...defaultBody,
                    conversionGrantCheckVendorAccount: true,
                    conversionGrantPaymentForm: true,
                    conversionGrantSendInformation: true,
                    conversionGrantSharePaymentDate: true,
                });

            default:
                return taskApiConversions.updateProcessConversionSupportGrantTask(defaultBody);
        }
    }

    updateConfirmAcademyRiskProtectionArrangements(
        taskDataId: string,
        projectType: ProjectType,
        rpaPolicyConfirm?: boolean,
        rpaOption?: RPAOption,
    ) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            projectType: projectType,
        };

        if (rpaPolicyConfirm) {
            return taskApiConversions.updateConfirmAcademyRiskProtectionArrangementsTask({
                ...defaultBody,
                rpaPolicyConfirm: true,
            });
        }
        if (rpaOption === "Commercial") {
            return taskApiConversions.updateConfirmAcademyRiskProtectionArrangementsTask({
                ...defaultBody,
                rpaOption: "Commercial",
                rpaReason: "Some reason for commercial RPA",
            });
        } else if (rpaOption) {
            return taskApiConversions.updateConfirmAcademyRiskProtectionArrangementsTask({
                ...defaultBody,
                rpaOption: rpaOption,
            });
        } else {
            return taskApiConversions.updateConfirmAcademyRiskProtectionArrangementsTask(defaultBody);
        }
    }

    updateSubleases(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            notApplicable: false,
            received: false,
            cleared: false,
            signed: false,
            saved: false,
            emailSigned: false,
            saveSigned: false,
            receiveSigned: false,
        };

        switch (status) {
            case "notApplicable":
                return taskApiConversions.updateSubleasesTask({
                    ...defaultBody,
                    notApplicable: true,
                });

            case "inProgress":
                return taskApiConversions.updateSubleasesTask({
                    ...defaultBody,
                    cleared: true,
                });

            case "completed":
                return taskApiConversions.updateSubleasesTask({
                    taskDataId: { value: taskDataId },
                    notApplicable: false,
                    received: true,
                    cleared: true,
                    signed: true,
                    saved: true,
                    emailSigned: true,
                    saveSigned: true,
                    receiveSigned: true,
                });

            default:
                return taskApiConversions.updateSubleasesTask(defaultBody);
        }
    }

    updateThirdPartyLeases(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            notApplicable: false,
            email: false,
            receive: false,
            save: false,
        };

        switch (status) {
            case "notApplicable":
                return taskApiConversions.updateThirdPartyLeasesTask({ ...defaultBody, notApplicable: true });
            case "inProgress":
                return taskApiConversions.updateThirdPartyLeasesTask({ ...defaultBody, email: true });
            case "completed":
                return taskApiConversions.updateThirdPartyLeasesTask({
                    taskDataId: { value: taskDataId },
                    notApplicable: false,
                    email: true,
                    receive: true,
                    save: true,
                });
            default:
                return taskApiConversions.updateThirdPartyLeasesTask(defaultBody);
        }
    }

    updateTenancyAtWill(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            beingUsed: undefined,
            licenceToOccupyBeingUsed: undefined,
            received: false,
            cleared: false,
            emailSigned: false,
            saveSigned: false,
            receiveSigned: false,
        };
        switch (status) {
            case "inProgress":
                return taskApiConversions.updateTenancyAtWillTask({
                    ...defaultBody,
                    beingUsed: true,
                    emailSigned: true,
                });

            case "completed":
                return taskApiConversions.updateTenancyAtWillTask({
                    ...defaultBody,
                    beingUsed: true,
                    received: true,
                    cleared: true,
                    emailSigned: true,
                    receiveSigned: true,
                    saveSigned: true,
                });
            default:
                return taskApiConversions.updateTenancyAtWillTask(defaultBody);
        }
    }

    updateTrustModificationOrder(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            notApplicable: false,
            received: false,
            sent: false,
            cleared: false,
            saved: false,
        };
        switch (status) {
            case "notApplicable":
                return taskApiConversions.updateTrustModificationOrderTask({
                    ...defaultBody,
                    notApplicable: true,
                });

            case "inProgress":
                return taskApiConversions.updateTrustModificationOrderTask({
                    ...defaultBody,
                    received: true,
                });

            case "completed":
                return taskApiConversions.updateTrustModificationOrderTask({
                    taskDataId: { value: taskDataId },
                    notApplicable: false,
                    received: true,
                    sent: true,
                    cleared: true,
                    saved: true,
                });

            default:
                return taskApiConversions.updateTrustModificationOrderTask(defaultBody);
        }
    }

    updateConfirmStatutoryConsultation(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            notApplicable: false,
            statutoryConsultationComplete: false,
        };

        switch (status) {
            case "notApplicable":
                return taskApiConversions.updateConfirmStatutoryConsultationTask({
                    ...defaultBody,
                    notApplicable: true,
                });

            case "completed":
                return taskApiConversions.updateConfirmStatutoryConsultationTask({
                    ...defaultBody,
                    notApplicable: false,
                    statutoryConsultationComplete: true,
                });

            default:
                return taskApiConversions.updateConfirmStatutoryConsultationTask(defaultBody);
        }
    }

    public updatePostDecisionActions(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            applicationUploaded: false,
            academyOrderUploaded: false,
            laProformaUploaded: false,
        };

        switch (status) {
            case "inProgress":
                return taskApiConversions.updatePostDecisionActionsTask({
                    ...defaultBody,
                    applicationUploaded: true,
                    academyOrderUploaded: true,
                });

            case "completed":
                return taskApiConversions.updatePostDecisionActionsTask({
                    taskDataId: { value: taskDataId },
                    applicationUploaded: true,
                    academyOrderUploaded: true,
                    laProformaUploaded: true,
                });

            default:
                return taskApiConversions.updatePostDecisionActionsTask(defaultBody);
        }
    }

    updateTupeConsultation(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            projectType: ProjectType.Conversion, // ProjectType.Conversion
            completed: false,
        };

        if (status === 'completed')
            return taskApiConversions.updateTupeConsultationTask({
                ...defaultBody,
                completed: true,
            });

        return taskApiConversions.updateTupeConsultationTask(defaultBody);
    }

    updatePrivateFinanceInitiative(taskDataId: string, status: TaskStatus) {
        const defaultBody = {
            taskDataId: { value: taskDataId },
            projectType: ProjectType.Conversion,
            notApplicable: null,
            supplementaryFundingAgreementPfiClausesInserted: null,
            masterFundingAgreementPfiClausesInserted: null,
            received: null,
            documentsSentToSOPUForClearance: null,
            cleared: null,
            draftSaved: null,
            signedByAllStakeHolders: null,
            finalVersionSavedInSharepointFolder: null,
        };

        switch (status) {
            case "notApplicable":
                return taskApiConversions.updatePrivateFinanceInitiativeTask({
                    ...defaultBody,
                    notApplicable: true,
                });

            case "inProgress":
                return taskApiConversions.updatePrivateFinanceInitiativeTask({
                    ...defaultBody,
                    supplementaryFundingAgreementPfiClausesInserted: true,
                });

            case "completed":
                return taskApiConversions.updatePrivateFinanceInitiativeTask({
                    taskDataId: { value: taskDataId },
                    projectType: ProjectType.Conversion,
                    notApplicable: false,
                    supplementaryFundingAgreementPfiClausesInserted: true,
                    masterFundingAgreementPfiClausesInserted: true,
                    received: true,
                    documentsSentToSOPUForClearance: true,
                    cleared: true,
                    draftSaved: true,
                    signedByAllStakeHolders: true,
                    finalVersionSavedInSharepointFolder: true,
                });

            default:
                return taskApiConversions.updatePrivateFinanceInitiativeTask(defaultBody);
        }
    }
}

const taskHelperConversions = new TaskHelperConversions();

export default taskHelperConversions;
