const pptxgen = require("pptxgenjs");
const fs = require("fs");

const pptx = new pptxgen();
pptx.layout = "LAYOUT_16x9";
pptx.title = "GreenTrack - Soutenance";
pptx.author = "Khalil Benkhali";

// Couleurs
const GREEN = "2D5A27";
const DARK = "1A1A2E";
const LIGHT_GREEN = "4CAF50";
const BLUE = "2196F3";
const WHITE = "FFFFFF";

// Fonction helper pour créer un slide avec fond dégradé
function createSlide(title, bgColor = DARK) {
    const slide = pptx.addSlide();
    slide.background = { color: bgColor };
    if (title) {
        slide.addText(title, {
            x: 0.5, y: 0.3, w: "90%", h: 0.8,
            fontSize: 36, bold: true, color: LIGHT_GREEN,
            fontFace: "Arial"
        });
    }
    return slide;
}

// SLIDE 1: Titre
let slide = pptx.addSlide();
slide.background = { color: GREEN };
slide.addText("🌱 GreenTrack", {
    x: 0, y: 2, w: "100%", h: 1.5,
    fontSize: 60, bold: true, color: WHITE, align: "center",
    fontFace: "Arial", shadow: { type: "outer", blur: 10, offset: 3, angle: 45, color: "000000" }
});
slide.addText("Analyse de l'Empreinte Carbone des Pipelines CI/CD", {
    x: 0, y: 3.5, w: "100%", h: 0.6,
    fontSize: 24, color: WHITE, align: "center", fontFace: "Arial"
});
slide.addText("Khalil Benkhali\nSoutenance 2026", {
    x: 0, y: 4.5, w: "100%", h: 1,
    fontSize: 18, color: WHITE, align: "center", fontFace: "Arial"
});

// SLIDE 2: Sommaire
slide = createSlide("📋 Sommaire");
const sommaire = ["1. Contexte et Problématique", "2. Objectifs du Projet", "3. Architecture Technique", 
    "4. Fonctionnement", "5. Calcul Carbone", "6. Technologies", "7. Démonstration", "8. Perspectives"];
sommaire.forEach((item, i) => {
    slide.addText(item, {
        x: 1, y: 1.3 + i * 0.55, w: 8, h: 0.5,
        fontSize: 22, color: WHITE, fontFace: "Arial"
    });
});

// SLIDE 3: Contexte
slide = createSlide("🌍 Contexte");
slide.addText("4%", {
    x: 3.5, y: 1.5, w: 3, h: 1.5,
    fontSize: 100, bold: true, color: LIGHT_GREEN, align: "center"
});
slide.addText("des émissions mondiales de GES", {
    x: 2, y: 3, w: 6, h: 0.5,
    fontSize: 20, color: WHITE, align: "center"
});
const contextItems = ["⚡ 1% de l'électricité mondiale", "🔄 Millions de pipelines/jour", "📊 Peu de mesures disponibles"];
contextItems.forEach((item, i) => {
    slide.addText(item, { x: 1, y: 3.8 + i * 0.5, w: 8, h: 0.5, fontSize: 18, color: WHITE });
});

// SLIDE 4: Problématique
slide = createSlide("❓ Problématique");
slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, {
    x: 1, y: 1.5, w: 8, h: 1.5, fill: { color: "FF9800", transparency: 80 },
    line: { color: "FF9800", width: 2 }
});
slide.addText("Comment mesurer et réduire l'empreinte carbone des pipelines CI/CD ?", {
    x: 1.2, y: 1.7, w: 7.6, h: 1.1, fontSize: 22, color: WHITE, align: "center", italic: true
});
const defis = ["🔍 Absence de visibilité sur la consommation", "🎯 Difficulté à isoler les ressources", "📏 Manque de standards"];
defis.forEach((item, i) => {
    slide.addText(item, { x: 1, y: 3.3 + i * 0.6, w: 8, h: 0.5, fontSize: 18, color: WHITE });
});

// SLIDE 5: Objectifs
slide = createSlide("🎯 Objectifs");
slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: 0.5, y: 1.2, w: 4.3, h: 3.5, fill: { color: "16213E" }, line: { color: LIGHT_GREEN } });
slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: 5.2, y: 1.2, w: 4.3, h: 3.5, fill: { color: "16213E" }, line: { color: BLUE } });
slide.addText("Principaux", { x: 0.5, y: 1.3, w: 4.3, h: 0.5, fontSize: 20, bold: true, color: LIGHT_GREEN, align: "center" });
slide.addText("Secondaires", { x: 5.2, y: 1.3, w: 4.3, h: 0.5, fontSize: 20, bold: true, color: BLUE, align: "center" });
const objP = ["• Mesurer CPU/Mémoire", "• Calculer empreinte carbone", "• Historique des exécutions", "• Comparaison versions"];
const objS = ["• Interface intuitive", "• API RESTful", "• Multi-projets", "• Détection auto changements"];
objP.forEach((t, i) => slide.addText(t, { x: 0.7, y: 1.9 + i * 0.6, w: 4, h: 0.5, fontSize: 16, color: WHITE }));
objS.forEach((t, i) => slide.addText(t, { x: 5.4, y: 1.9 + i * 0.6, w: 4, h: 0.5, fontSize: 16, color: WHITE }));

// SLIDE 6: Architecture
slide = createSlide("🏗️ Architecture");
// Frontend
slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: 2, y: 1.2, w: 6, h: 0.7, fill: { color: BLUE } });
slide.addText("Frontend (Next.js)", { x: 2, y: 1.25, w: 6, h: 0.6, fontSize: 16, color: WHITE, align: "center", bold: true });
slide.addText("▼", { x: 4.8, y: 1.85, w: 0.5, h: 0.4, fontSize: 20, color: LIGHT_GREEN, align: "center" });
// Backend
slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: 1.5, y: 2.3, w: 7, h: 1.2, fill: { color: LIGHT_GREEN } });
slide.addText("Backend API (ASP.NET Core)", { x: 1.5, y: 2.35, w: 7, h: 0.5, fontSize: 16, color: WHITE, align: "center", bold: true });
slide.addText("Pipeline | Docker | Carbon", { x: 1.5, y: 2.85, w: 7, h: 0.4, fontSize: 14, color: WHITE, align: "center" });
slide.addText("▼", { x: 4.8, y: 3.45, w: 0.5, h: 0.4, fontSize: 20, color: LIGHT_GREEN, align: "center" });
// Bottom services
const services = [["PostgreSQL", 1.5], ["Docker", 4], ["Prometheus", 6.5]];
services.forEach(([name, x]) => {
    slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: x, y: 3.9, w: 2.2, h: 0.7, fill: { color: "FF9800" } });
    slide.addText(name, { x: x, y: 3.95, w: 2.2, h: 0.6, fontSize: 14, color: WHITE, align: "center", bold: true });
});

// SLIDE 7: Docker Services
slide = createSlide("🐳 Infrastructure Docker");
const dockerServices = [
    ["API", "5000", "ASP.NET Core"], ["Frontend", "3001", "Next.js"], ["Database", "5432", "PostgreSQL"],
    ["Prometheus", "9090", "Métriques"], ["Grafana", "3000", "Dashboards"], ["X-Ray", "2000", "AWS Tracing"]
];
dockerServices.forEach((s, i) => {
    const x = 0.5 + (i % 3) * 3.2;
    const y = 1.3 + Math.floor(i / 3) * 1.8;
    slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: x, y: y, w: 3, h: 1.5, fill: { color: "1A237E" }, line: { color: BLUE } });
    slide.addText(s[1], { x: x + 0.8, y: y + 0.1, w: 1.4, h: 0.4, fontSize: 12, color: WHITE, align: "center", fill: { color: BLUE } });
    slide.addText(s[0], { x: x, y: y + 0.55, w: 3, h: 0.4, fontSize: 16, bold: true, color: WHITE, align: "center" });
    slide.addText(s[2], { x: x, y: y + 0.95, w: 3, h: 0.4, fontSize: 12, color: "AAAAAA", align: "center" });
});

// SLIDE 8: Workflow
slide = createSlide("⚙️ Workflow");
const steps = [["1", "📥", "Clonage"], ["2", "🔍", "Détection"], ["3", "🐳", "Exécution"], ["4", "🌱", "Calcul CO₂"]];
steps.forEach((s, i) => {
    const x = 0.8 + i * 2.4;
    slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: x, y: 1.8, w: 2, h: 2.2, fill: { color: "1E3C2A" }, line: { color: LIGHT_GREEN } });
    slide.addText(s[0], { x: x + 0.7, y: 1.5, w: 0.6, h: 0.5, fontSize: 14, bold: true, color: WHITE, align: "center", fill: { color: LIGHT_GREEN } });
    slide.addText(s[1], { x: x, y: 2.1, w: 2, h: 0.8, fontSize: 36, align: "center" });
    slide.addText(s[2], { x: x, y: 2.9, w: 2, h: 0.5, fontSize: 14, color: WHITE, align: "center" });
    if (i < 3) slide.addText("→", { x: x + 2, y: 2.5, w: 0.4, h: 0.5, fontSize: 24, color: LIGHT_GREEN });
});

// SLIDE 9: Calcul Carbone
slide = createSlide("🧮 Calcul de l'Empreinte Carbone");
slide.background = { color: "0F2027" };
const formulas = [
    ["Puissance CPU", "P = Pmin + U × (PTDP - Pmin)"],
    ["Énergie", "E = (P × PUE × t) / 1000 kWh"],
    ["Carbone Total", "C = E × Icarbon + Cembodied"]
];
formulas.forEach((f, i) => {
    const x = 0.5 + i * 3.2;
    slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: x, y: 1.5, w: 3, h: 2, fill: { color: "203A43", transparency: 50 }, line: { color: "81C784" } });
    slide.addText(f[0], { x: x, y: 1.6, w: 3, h: 0.5, fontSize: 16, color: "81C784", align: "center" });
    slide.addText(f[1], { x: x, y: 2.2, w: 3, h: 0.8, fontSize: 14, color: WHITE, align: "center" });
});

// SLIDE 10: Technologies
slide = createSlide("🛠️ Technologies");
slide.addShape(pptx.shapes.OVAL, { x: 3.8, y: 2, w: 2.4, h: 2.4, fill: { color: LIGHT_GREEN } });
slide.addText("GreenTrack", { x: 3.8, y: 2.8, w: 2.4, h: 0.6, fontSize: 14, bold: true, color: WHITE, align: "center" });
const techs = [[".NET 8", 1, 1], ["Next.js", 4, 0.5], ["Docker", 7, 1], ["PostgreSQL", 8, 2.5], 
    ["Prometheus", 7, 4], ["Grafana", 4, 4.5], ["AWS", 1, 4], ["GitLab CI", 0, 2.5]];
techs.forEach(([name, x, y]) => {
    slide.addShape(pptx.shapes.OVAL, { x: x, y: y, w: 1.8, h: 0.8, fill: { color: "1A237E" }, line: { color: BLUE } });
    slide.addText(name, { x: x, y: y + 0.15, w: 1.8, h: 0.5, fontSize: 11, color: WHITE, align: "center" });
});

// SLIDE 11: Résultats
slide = createSlide("📈 Résultats");
const results = [["0.446", "minutes", "Durée"], ["128.88", "Watts", "CPU"], ["0.695", "g CO₂e", "Empreinte"]];
results.forEach((r, i) => {
    const x = 1 + i * 3;
    slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: x, y: 1.3, w: 2.8, h: 2.2, fill: { color: "16213E" }, line: { color: LIGHT_GREEN } });
    slide.addText(r[0], { x: x, y: 1.5, w: 2.8, h: 0.9, fontSize: 40, bold: true, color: i === 2 ? LIGHT_GREEN : BLUE, align: "center" });
    slide.addText(r[1], { x: x, y: 2.3, w: 2.8, h: 0.4, fontSize: 14, color: "AAAAAA", align: "center" });
    slide.addText(r[2], { x: x, y: 2.7, w: 2.8, h: 0.4, fontSize: 16, color: WHITE, align: "center" });
});
// Breakdown bar
slide.addShape(pptx.shapes.RECTANGLE, { x: 1, y: 3.8, w: 5.6, h: 0.5, fill: { color: LIGHT_GREEN } });
slide.addShape(pptx.shapes.RECTANGLE, { x: 6.6, y: 3.8, w: 2.4, h: 0.5, fill: { color: "FF9800" } });
slide.addText("Opérationnel 70%", { x: 1, y: 3.8, w: 5.6, h: 0.5, fontSize: 12, color: WHITE, align: "center" });
slide.addText("Embarqué 30%", { x: 6.6, y: 3.8, w: 2.4, h: 0.5, fontSize: 12, color: WHITE, align: "center" });

// SLIDE 12: Perspectives
slide = createSlide("🚀 Perspectives");
slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: 0.5, y: 1.2, w: 4.3, h: 3.2, fill: { color: "16213E" }, line: { color: LIGHT_GREEN } });
slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: 5.2, y: 1.2, w: 4.3, h: 3.2, fill: { color: "16213E" }, line: { color: BLUE } });
slide.addText("Court terme", { x: 0.5, y: 1.3, w: 4.3, h: 0.5, fontSize: 18, bold: true, color: LIGHT_GREEN, align: "center" });
slide.addText("Long terme", { x: 5.2, y: 1.3, w: 4.3, h: 0.5, fontSize: 18, bold: true, color: BLUE, align: "center" });
const perspC = ["→ Dashboard temps réel", "→ Alertes seuils carbone", "→ Support GitHub Actions", "→ Export PDF"];
const perspL = ["→ API intensité carbone live", "→ ML prédiction durée", "→ Recommandations auto", "→ Multi-cloud"];
perspC.forEach((t, i) => slide.addText(t, { x: 0.7, y: 1.9 + i * 0.55, w: 4, h: 0.5, fontSize: 14, color: WHITE }));
perspL.forEach((t, i) => slide.addText(t, { x: 5.4, y: 1.9 + i * 0.55, w: 4, h: 0.5, fontSize: 14, color: WHITE }));

// SLIDE 13: Conclusion
slide = pptx.addSlide();
slide.background = { color: "11998E" };
slide.addText("✅ Conclusion", { x: 0.5, y: 0.3, w: 9, h: 0.8, fontSize: 36, bold: true, color: WHITE });
const conclusions = ["✅ Mesure empreinte carbone CI/CD", "✅ Exécution isolée et sécurisée", "✅ Suivi historique", "✅ Sensibilisation environnementale"];
conclusions.forEach((c, i) => {
    slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: 1, y: 1.3 + i * 0.7, w: 8, h: 0.6, fill: { color: WHITE, transparency: 80 } });
    slide.addText(c, { x: 1.2, y: 1.35 + i * 0.7, w: 7.6, h: 0.5, fontSize: 18, color: WHITE });
});
slide.addShape(pptx.shapes.ROUNDED_RECTANGLE, { x: 1.5, y: 4.2, w: 7, h: 0.7, fill: { color: "000000", transparency: 70 } });
slide.addText("Première étape vers un développement logiciel durable", { x: 1.5, y: 4.25, w: 7, h: 0.6, fontSize: 16, color: WHITE, align: "center", bold: true });

// SLIDE 14: Questions
slide = pptx.addSlide();
slide.background = { color: GREEN };
slide.addText("❓ Questions", { x: 0, y: 1.5, w: "100%", h: 1, fontSize: 60, bold: true, color: WHITE, align: "center" });
slide.addText("Merci de votre attention !", { x: 0, y: 2.8, w: "100%", h: 0.6, fontSize: 28, color: WHITE, align: "center" });
slide.addText("📧 khalil.benkhali@email.com\n🔗 gitlab.com/khalil_benkhali/GreenTrack", {
    x: 0, y: 3.8, w: "100%", h: 1, fontSize: 16, color: WHITE, align: "center"
});

// Save
pptx.writeFile({ fileName: "/workspaces/GreenTrack/docs/presentation/GreenTrack_Presentation.pptx" })
    .then(() => console.log("✅ PowerPoint créé: GreenTrack_Presentation.pptx"))
    .catch(err => console.error(err));
