import { Button, Col, Row } from "react-bootstrap";
import { useNavigate } from "react-router-dom";
import { ArrowRight } from "react-bootstrap-icons";
import { AgGridReact } from "ag-grid-react";

import { jFetch, terminalTheme } from "Global/Libraries";

export default function Projects() {
    const navigate = useNavigate();

    const onRowClicked = (e) => {
        if (!e.data) return;
        // Prefer Name, fall back to GitName
        const slug = e.data.name || e.data.gitName;
        if (slug) navigate(`/projects/${encodeURIComponent(slug)}`);
    };

    const datasource = {
        getRows: async (params) => {
            const colToField = (col) => {
                switch (col) {
                    case "project":     return "Name";
                    case "description": return "Description";
                    case "projectType":        return "Type";
                    default:            return col ?? "";
                }
            };

            const sort = params.sortModel[0];
            const pageSize = params.endRow - params.startRow;
            const page = Math.floor(params.startRow / pageSize) + 1;

            const query = new URLSearchParams({
                page: String(page),
                pageSize: String(pageSize),
                sortField: colToField(sort?.colId),
                asc: String(sort?.sort === "asc" || sort?.sort === undefined),
                search: "",
            });

            const response = await jFetch(`/personal/projects?${query}`);
            const data = await response.json();

            params.successCallback(
                data.items.map(item => ({
                    // display name: Name if present, else GitName
                    project: item.name || item.gitName,
                    name: item.name,
                    gitName: item.gitName,
                    projectType: item.projectType,
                    description: item.description,
                })),
                data.totalCount
            );
        }
    };

    return (
        <div>
            <Row className="justify-content-center mt-5">
                <Col xs={10}>
                    <Row className="align-items-center">
                        <Col className="experience-title-col">
                            <h1>Projects</h1>
                        </Col>
                        <Col className="experience-title-col justify-content-end mx-5 mt-5">
                            <Button onClick={() => navigate('/contact')}>
                                Get in contact!
                                <ArrowRight className="mx-1" />
                            </Button>
                        </Col>
                    </Row>
                </Col>
            </Row>

            <Row className="grid-row justify-content-center grid-row">
                <Col className="grid-col mt-4" xs={8}>
                    Click a project to learn more about it.
                    <AgGridReact
                        theme={terminalTheme}
                        rowModelType="infinite"
                        datasource={datasource}
                        onRowClicked={onRowClicked}
                        columnDefs={[
                            { field: "project", flex: 2 },
                            { field: "projectType", flex: 1 },
                            { field: "description", flex: 4 },
                        ]}
                    />
                </Col>
            </Row>
        </div>
    );
}