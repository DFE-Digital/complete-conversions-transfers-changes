import { Logger } from "cypress/common/logger";
import projectApi from "cypress/api/projectApi";
import projectRemover from "cypress/api/projectRemover";
import { ProjectBuilder } from "cypress/api/projectBuilder";

const refreshIntervalSeconds = 15;

const existingProject = ProjectBuilder.createConversionProjectRequest({ urn: 151111, prepareId: 900101 });
const neverCreatedPrepareId = 900102;
const createdWhileWaitingProject = ProjectBuilder.createConversionProjectRequest({ urn: 151114, prepareId: 900103 });

describe("Project handover holding page", () => {
    before(() => {
        projectRemover.removeProjectIfItExists(existingProject.urn);
        projectRemover.removeProjectIfItExists(createdWhileWaitingProject.urn);
        projectApi.createConversionProject(existingProject);
    });

    beforeEach(() => {
        cy.login();
        cy.acceptCookies();
    });

    it("redirects straight to the handover check page when the project already exists in Complete", () => {
        Logger.log("Visit the holding page for a prepareId that already has a matching project");
        cy.visit(`/project-handover/${existingProject.prepareId}`);

        Logger.log("Verify we are redirected without ever seeing the waiting copy");
        cy.url().should("include", "/projects/all/handover/").and("include", "/check");
    });

    it("shows a waiting message and keeps auto-refreshing while no matching project exists", () => {
        Logger.log("Visit the holding page for a prepareId with no matching project yet");
        cy.visit(`/project-handover/${neverCreatedPrepareId}`);

        cy.contains("h1", "We’re setting up this project in");
        cy.contains("This usually takes less than a minute.");
        cy.url().should("include", `/project-handover/${neverCreatedPrepareId}`);

        Logger.log("Wait for the meta-refresh tag to reload the page without any JavaScript");
        cy.url({ timeout: (refreshIntervalSeconds + 10) * 1000 }).should("include", "startedAt=");

        Logger.log("Still well within the timeout threshold, so the waiting copy should still be shown");
        cy.contains("h1", "We’re setting up this project in");

        cy.executeAccessibilityTests();
    });

    it("shows a timed out message once the configured timeout threshold has elapsed", () => {
        Logger.log("Visit the holding page with a startedAt timestamp from 2 minutes ago, so the timeout threshold has already been exceeded");
        const twoMinutesAgoUnixSeconds = Math.floor(Date.now() / 1000) - 120;
        cy.visit(`/project-handover/${neverCreatedPrepareId}?startedAt=${twoMinutesAgoUnixSeconds}`);

        Logger.log("Verify the timed out message is shown immediately");
        cy.contains("h1", "This project is taking longer than usual to set up");
        cy.contains("If the project has not appeared in Complete after an hour, contact service support.");

        cy.executeAccessibilityTests();
    });

    it("redirects to the handover check page once the project appears while the page is waiting", () => {
        Logger.log("Visit the holding page before the project has been created");
        cy.visit(`/project-handover/${createdWhileWaitingProject.prepareId}`);
        cy.contains("h1", "We’re setting up this project in");

        Logger.log("Create the matching project in Complete while the page is still waiting");
        projectApi.createConversionProject(createdWhileWaitingProject);

        Logger.log("The next auto-refresh should find the project and redirect to the handover check page");
        cy.url({ timeout: (refreshIntervalSeconds * 2 + 20) * 1000 }).should("include", "/check");
    });
});
