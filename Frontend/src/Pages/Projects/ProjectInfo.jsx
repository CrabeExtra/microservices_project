import { useEffect, useState } from "react";
import { Col, Row, Spinner } from "react-bootstrap";
import { useParams } from "react-router-dom";
import ReactMarkdown from "react-markdown";

import { jFetch } from "Global/Libraries";

const GITHUB_USERNAME = "CrabeExtra"; // TODO: I should probably store this elsewhere, fine for now.

export default function ProjectInfo() {
    const { projectName } = useParams();
    const [project, setProject] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        let cancelled = false;

        (async () => {
            setLoading(true);
            setError(null);
            try {
                const query = new URLSearchParams({
                    page: "1",
                    pageSize: "1",
                    search: projectName ?? "",
                });

                const response = await jFetch(`/personal/projects?${query}`);
                if (!response.ok) throw new Error(`Failed to load project (${response.status})`);

                const data = await response.json();
                const first = data?.items?.[0] ?? null;

                if (!cancelled) {
                    if (first) setProject(first);
                    else setError(`Project "${projectName}" not found.`);
                }
            } catch (err) {
                if (!cancelled) setError(err.message);
            } finally {
                if (!cancelled) setLoading(false);
            }
        })();

        return () => { cancelled = true; };
    }, [projectName]);

    if (loading) return <Spinner animation="border" className="m-5" />;
    if (error) return <p className="m-5">{error}</p>;
    if (!project) return <p className="m-5">No project found.</p>;

    const displayName = project.name || project.gitName;
    const repoUrl = project.gitName
        ? `https://github.com/${GITHUB_USERNAME}/${project.gitName}`
        : null;

    return (
        <Col className="align-items-center container-col">
            <Row className="justify-content-center mt-5">
                <Col xs={10}>
                    <h1>{displayName}</h1>
                    {repoUrl && (
                        <a href={repoUrl} target="_blank" rel="noopener noreferrer">
                            View on GitHub
                        </a>
                    )}
                </Col>
            </Row>

            {project.description && (
                <Row className="justify-content-center my-1">
                    <Col xs={10}>
                        <h2>Description</h2>
                        <p>{project.description}</p>
                    </Col>
                </Row>
            )}

            <Row className="justify-content-center my-1">
                <Col xs={10} className="project-readme">
                    <h2>ReadMe</h2>
                    {project.readMe
                        ? <ReactMarkdown>{project.readMe}</ReactMarkdown>
                        : <p>No README available for this project.</p>}
                </Col>
            </Row>
        </Col>
    );
}